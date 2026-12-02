using BarAPI.Data;
using BarAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace BarAPI.Services;

public class AuditoriaService : IAuditoriaService
{
    private readonly BarDbContext _context;

    public AuditoriaService(BarDbContext context)
    {
        _context = context;
    }

    public void RegistrarCambio(
        int productoId,
        int cantidadAnterior,
        int cantidadNueva,
        string justificacion,
        string usuario,
        string operacion)
    {
        var auditoria = new CambioStock
        {
            ProductoId = productoId,
            CantidadAnterior = cantidadAnterior,
            CantidadNueva = cantidadNueva,
            Justificacion = justificacion,
            Usuario = usuario,
            Operacion = operacion,
            FechaCambio = DateTime.UtcNow
        };

        _context.CambiosStock.Add(auditoria);
    }

    public async Task<List<CambioStock>>
        ObtenerHistorialProductoAsync(int productoId)
    {
        return await _context.CambiosStock
            .AsNoTracking()
            .Include(c => c.Producto)
            .Where(c => c.ProductoId == productoId)
            .OrderByDescending(c => c.FechaCambio)
            .ToListAsync();
    }

    public async Task<List<CambioStock>>
        ObtenerHistorialCompletoAsync()
    {
        return await _context.CambiosStock
            .AsNoTracking()
            .Include(c => c.Producto)
            .OrderByDescending(c => c.FechaCambio)
            .ToListAsync();
    }
}