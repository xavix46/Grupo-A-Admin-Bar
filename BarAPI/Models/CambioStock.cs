using System.ComponentModel.DataAnnotations;

namespace BarAPI.Models;

public class CambioStock
{
    public int Id { get; set; }

    public int ProductoId { get; set; }

    public Producto Producto { get; set; } = null!;

    public DateTime FechaCambio { get; set; }

    [Range(0, int.MaxValue)]
    public int CantidadAnterior { get; set; }

    [Range(0, int.MaxValue)]
    public int CantidadNueva { get; set; }

    [Required]
    [StringLength(500)]
    public string Justificacion { get; set; } = string.Empty;

    [Required]
    public string Usuario { get; set; } = string.Empty;

    [Required]
    [StringLength(30)]
    public string Operacion { get; set; } = "Stock";
}