using BarCliente.Models;
using System.Net;
using System.Net.Http.Json;

namespace BarCliente.Services;

public class AuditoriaService
{
    private readonly HttpClient _http;

    public AuditoriaService(HttpClient http)
    {
        _http = http;
    }

    public async Task<List<CambioStock>>
        ObtenerHistorialProductoAsync(int id)
    {
        using var respuesta = await _http.GetAsync(
            $"api/Auditoria/producto/{id}");

        if (respuesta.StatusCode == HttpStatusCode.NotFound)
            return new List<CambioStock>();

        respuesta.EnsureSuccessStatusCode();

        return await respuesta.Content
            .ReadFromJsonAsync<List<CambioStock>>() ?? new();
    }

    public async Task<List<CambioStock>>
        ObtenerHistorialCompletoAsync()
    {
        return await _http.GetFromJsonAsync<List<CambioStock>>(
            "api/Auditoria/historial-completo") ?? new();
    }
}