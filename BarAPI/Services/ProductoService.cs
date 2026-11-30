using BarAPI.Data;
using BarAPI.DTOs;
using BarAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace BarAPI.Services;

public class ProductoService : IProductoService
{
    private readonly BarDbContext _context;
    private readonly IAuditoriaService _auditoria;

    public ProductoService(
        BarDbContext context,
        IAuditoriaService auditoria)
    {
        _context = context;
        _auditoria = auditoria;
    }

    // Consultar productos activos
    public async Task<List<ProductoDto>> ObtenerProductosAsync()
    {
        var productos = await _context.Productos
            .AsNoTracking()
            .Where(p => p.Activo)
            .ToListAsync();

        return productos.Select(ConvertirDto).ToList();
    }

    // Consultar un producto por ID
    public async Task<ProductoDto?> ObtenerProductoAsync(int id)
    {
        var producto = await _context.Productos
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.Id == id && p.Activo);

        if (producto == null)
            return null;

        return ConvertirDto(producto);
    }

    // Crear un producto
    public async Task<ProductoDto> CrearProductoAsync(
        ProductoCreateRequest request, string usuario)
    {
        var producto = new Producto
        {
            Nombre = request.Nombre.Trim(),
            Descripcion = request.Descripcion.Trim(),
            Valor = request.Valor,
            Cantidad = request.Cantidad,
            Tipo = request.Tipo,
            Activo = true
        };

        using var transaccion =
            await _context.Database.BeginTransactionAsync();

        _context.Productos.Add(producto);
        await _context.SaveChangesAsync();

        _auditoria.RegistrarCambio(
            producto.Id,
            0,
            producto.Cantidad,
            "Creación del producto",
            usuario,
            "Creacion");

        await _context.SaveChangesAsync();
        await transaccion.CommitAsync();

        return ConvertirDto(producto);
    }

    // Editar nombre y descripción
    public async Task<bool> EditarProductoAsync(
        int id, ProductoUpdateRequest request, string usuario)
    {
        var producto = await _context.Productos.FindAsync(id);

        if (producto == null || !producto.Activo)
            return false;

        var nombre = request.Nombre.Trim();
        var descripcion = request.Descripcion.Trim();

        if (producto.Nombre == nombre &&
            producto.Descripcion == descripcion)
            return true;

        producto.Nombre = nombre;
        producto.Descripcion = descripcion;

        _auditoria.RegistrarCambio(
            producto.Id,
            producto.Cantidad,
            producto.Cantidad,
            "Edición de nombre o descripción del producto",
            usuario,
            "Edicion");

        await _context.SaveChangesAsync();

        return true;
    }

    // Desactivar un producto
    public async Task<bool> DesactivarProductoAsync(
        int id, string usuario)
    {
        var producto = await _context.Productos.FindAsync(id);

        if (producto == null || !producto.Activo)
            return false;

        producto.Activo = false;

        _auditoria.RegistrarCambio(
            producto.Id,
            producto.Cantidad,
            producto.Cantidad,
            "Desactivación del producto",
            usuario,
            "Desactivacion");

        await _context.SaveChangesAsync();

        return true;
    }

    // Aumentar o disminuir el stock
    public async Task<(bool Ok, string Mensaje)>
        ModificarStockAsync(
            int id, StockRequest request, string usuario)
    {
        var producto = await _context.Productos.FindAsync(id);

        if (producto == null || !producto.Activo)
            return (false, "Producto no encontrado o inactivo");

        if (string.IsNullOrWhiteSpace(request.Justificacion))
            return (false, "Debe ingresar una justificación");

        if (request.Cambio == 0)
            return (false, "El cambio no puede ser cero");

        int cantidadAnterior = producto.Cantidad;
        long cantidadNueva = (long)cantidadAnterior + request.Cambio;

        if (cantidadNueva < 0)
            return (false, "El stock no puede ser negativo");

        if (cantidadNueva > int.MaxValue)
            return (false, "La cantidad supera el límite permitido");

        producto.Cantidad = (int)cantidadNueva;

        _auditoria.RegistrarCambio(
            producto.Id,
            cantidadAnterior,
            producto.Cantidad,
            request.Justificacion.Trim(),
            usuario,
            "Stock");

        await _context.SaveChangesAsync();

        return (true, "Stock actualizado correctamente");
    }

    // Convertir una entidad Producto a DTO
    private ProductoDto ConvertirDto(Producto producto)
    {
        return new ProductoDto
        {
            Id = producto.Id,
            Nombre = producto.Nombre,
            Descripcion = producto.Descripcion,
            Valor = producto.Valor,
            Cantidad = producto.Cantidad,
            Tipo = producto.Tipo,
            Activo = producto.Activo
        };
    }
}