using BarAPI.Models;
using BarAPI.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BarAPI.Controllers;

[Authorize(Roles = Roles.SuperAdministrador + "," + Roles.Administrador)]
[ApiController]
[Route("api/[controller]")]
public class AuditoriaController : ControllerBase
{
    private readonly IAuditoriaService _auditoriaService;

    public AuditoriaController(
        IAuditoriaService auditoriaService)
    {
        _auditoriaService = auditoriaService;
    }

    [HttpGet("producto/{id}")]
    public async Task<ActionResult<List<CambioStock>>>
        ObtenerHistorialProducto(int id)
    {
        var historial = await _auditoriaService
            .ObtenerHistorialProductoAsync(id);

        if (historial.Count == 0)
            return NotFound(
                "No se encontraron registros para este producto");

        return Ok(historial);
    }

    [Authorize(Roles = Roles.SuperAdministrador)]
    [HttpGet("historial-completo")]
    public async Task<ActionResult<List<CambioStock>>>
        ObtenerHistorialCompleto()
    {
        var historial = await _auditoriaService
            .ObtenerHistorialCompletoAsync();

        return Ok(historial);
    }
}