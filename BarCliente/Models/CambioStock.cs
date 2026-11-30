namespace BarCliente.Models;

public class CambioStock
{
    public int Id { get; set; }

    public int ProductoId { get; set; }

    public ProductoDto? Producto { get; set; }

    public DateTime FechaCambio { get; set; }

    public int CantidadAnterior { get; set; }

    public int CantidadNueva { get; set; }

    public string Justificacion { get; set; } = string.Empty;

    public string Usuario { get; set; } = string.Empty;

    public string Operacion { get; set; } = string.Empty;
}