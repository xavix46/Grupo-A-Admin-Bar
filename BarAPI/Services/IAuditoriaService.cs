using BarAPI.Models;

namespace BarAPI.Services;

public interface IAuditoriaService
{
    void RegistrarCambio(
        int productoId,
        int cantidadAnterior,
        int cantidadNueva,
        string justificacion,
        string usuario,
        string operacion);

    Task<List<CambioStock>> ObtenerHistorialProductoAsync(
        int productoId);

    Task<List<CambioStock>> ObtenerHistorialCompletoAsync();
}