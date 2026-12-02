using BarAPI.DTOs;

namespace BarAPI.Services;

public interface IProductoService
{
    Task<List<ProductoDto>> ObtenerProductosAsync();

    Task<ProductoDto?> ObtenerProductoAsync(int id);

    Task<ProductoDto> CrearProductoAsync(
        ProductoCreateRequest request, string usuario);

    Task<bool> EditarProductoAsync(
        int id, ProductoUpdateRequest request, string usuario);

    Task<bool> DesactivarProductoAsync(
        int id, string usuario);

    Task<(bool Ok, string Mensaje)> ModificarStockAsync(
        int id, StockRequest request, string usuario);
}