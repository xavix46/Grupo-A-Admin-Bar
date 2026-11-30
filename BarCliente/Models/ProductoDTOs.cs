using System.ComponentModel.DataAnnotations;

namespace BarCliente.Models;

public enum TipoProducto
{
    Snack,
    Combo,
    Comida,
    Bebida,
    Coctel,
    Mocktail
}

public class ProductoDto
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Descripcion { get; set; } = string.Empty;
    public decimal Valor { get; set; }
    public int Cantidad { get; set; }
    public TipoProducto Tipo { get; set; }
    public bool Activo { get; set; }
}

public class ProductoCreateRequest
{
    [Required]
    [StringLength(100)]
    public string Nombre { get; set; } = string.Empty;

    [Required]
    [StringLength(500)]
    public string Descripcion { get; set; } = string.Empty;

    [Range(0.01, 999999.99)]
    public decimal Valor { get; set; }

    [Range(0, int.MaxValue)]
    public int Cantidad { get; set; }

    [EnumDataType(typeof(TipoProducto))]
    public TipoProducto Tipo { get; set; }
}

public class ProductoUpdateRequest
{
    [Required]
    [StringLength(100)]
    public string Nombre { get; set; } = string.Empty;

    [Required]
    [StringLength(500)]
    public string Descripcion { get; set; } = string.Empty;
}

public class StockRequest
{
    public int Cambio { get; set; }

    [Required(ErrorMessage = "Ingrese una justificación")]
    [StringLength(500)]
    public string Justificacion { get; set; } = string.Empty;
}