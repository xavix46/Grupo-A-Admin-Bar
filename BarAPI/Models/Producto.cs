using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BarAPI.Models;

public class Producto
{
    public int Id { get; set; }

    [Required]
    [StringLength(100)]
    public string Nombre { get; set; } = string.Empty;

    [Required]
    [StringLength(500)]
    public string Descripcion { get; set; } = string.Empty;

    [Range(0.01, 999999.99)]
    [Column(TypeName = "decimal(10,2)")]
    public decimal Valor { get; set; }

    [Range(0, int.MaxValue)]
    public int Cantidad { get; set; }

    public TipoProducto Tipo { get; set; }

    public bool Activo { get; set; } = true;
}