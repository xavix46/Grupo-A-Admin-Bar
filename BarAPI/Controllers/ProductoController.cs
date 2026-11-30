using BarAPI.DTOs;
using BarAPI.Models;
using BarAPI.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BarAPI.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class ProductoController : ControllerBase
{
    private readonly IProductoService _productoService;

    public ProductoController(IProductoService productoService)
    {
        _productoService = productoService;
    }

    [HttpGet]
    public async Task<ActionResult<List<ProductoDto>>>
        ObtenerProductos()
    {
        return Ok(await _productoService.ObtenerProductosAsync());
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ProductoDto>>
        ObtenerProducto(int id)
    {
        var producto =
            await _productoService.ObtenerProductoAsync(id);

        if (producto == null)
            return NotFound("Producto no encontrado");

        return Ok(producto);
    }

    [Authorize(Roles = Roles.SuperAdministrador)]
    [HttpPost]
    public async Task<IActionResult> CrearProducto(
        [FromBody] ProductoCreateRequest request)
    {
        var usuario = User.Identity!.Name!;

        var producto = await _productoService
            .CrearProductoAsync(request, usuario);

        return CreatedAtAction(
            nameof(ObtenerProducto),
            new { id = producto.Id },
            producto);
    }

    [Authorize(Roles = Roles.Administrador)]
    [HttpPut("{id}")]
    public async Task<IActionResult> EditarProducto(
        int id, [FromBody] ProductoUpdateRequest request)
    {
        var usuario = User.Identity!.Name!;

        var resultado = await _productoService
            .EditarProductoAsync(id, request, usuario);

        if (!resultado)
            return NotFound("Producto no encontrado o inactivo");

        return Ok(new
        {
            mensaje = "Producto actualizado correctamente"
        });
    }

    [Authorize(Roles = Roles.SuperAdministrador)]
    [HttpDelete("{id}")]
    public async Task<IActionResult> DesactivarProducto(int id)
    {
        var usuario = User.Identity!.Name!;

        var resultado = await _productoService
            .DesactivarProductoAsync(id, usuario);

        if (!resultado)
            return NotFound("Producto no encontrado o inactivo");

        return Ok(new
        {
            mensaje = "Producto desactivado correctamente"
        });
    }

    [Authorize(Roles = Roles.SuperAdministrador)]
    [HttpPost("{id}/stock")]
    public async Task<IActionResult> ModificarStock(
        int id, [FromBody] StockRequest request)
    {
        var usuario = User.Identity!.Name!;

        var resultado = await _productoService
            .ModificarStockAsync(id, request, usuario);

        if (!resultado.Ok)
            return BadRequest(new
            {
                mensaje = resultado.Mensaje
            });

        return Ok(new
        {
            mensaje = resultado.Mensaje
        });
    }
}