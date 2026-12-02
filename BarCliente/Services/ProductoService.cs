using BarCliente.Models;
using System.Net.Http.Json;

namespace BarCliente.Services;

public class ProductoService
{
    private readonly HttpClient _http;

    public ProductoService(HttpClient http)
    {
        _http = http;
    }

    public async Task<List<ProductoDto>> ObtenerProductosAsync()
    {
        return await _http.GetFromJsonAsync<List<ProductoDto>>(
            "api/Producto") ?? new();
    }

    public async Task<ProductoDto?> ObtenerProductoAsync(int id)
    {
        return await _http.GetFromJsonAsync<ProductoDto>(
            $"api/Producto/{id}");
    }

    public async Task<HttpResponseMessage> CrearProductoAsync(
        ProductoCreateRequest producto)
    {
        return await _http.PostAsJsonAsync(
            "api/Producto", producto);
    }

    public async Task<HttpResponseMessage> EditarProductoAsync(
        int id, ProductoUpdateRequest producto)
    {
        return await _http.PutAsJsonAsync(
            $"api/Producto/{id}", producto);
    }

    public async Task<HttpResponseMessage> ModificarStockAsync(
        int id, StockRequest stock)
    {
        return await _http.PostAsJsonAsync(
            $"api/Producto/{id}/stock", stock);
    }

    public async Task<HttpResponseMessage> DesactivarProductoAsync(
        int id)
    {
        return await _http.DeleteAsync($"api/Producto/{id}");
    }
}