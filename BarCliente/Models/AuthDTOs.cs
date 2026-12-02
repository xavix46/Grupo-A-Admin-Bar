using System.ComponentModel.DataAnnotations;

namespace BarCliente.Models;

public class LoginRequest
{
    [Required(ErrorMessage = "Ingrese el usuario")]
    public string Usuario { get; set; } = string.Empty;

    [Required(ErrorMessage = "Ingrese la contraseña")]
    public string Password { get; set; } = string.Empty;
}

public class AuthResponse
{
    public string Token { get; set; } = string.Empty;

    public DateTime Expira { get; set; }

    public string Usuario { get; set; } = string.Empty;

    public List<string> Roles { get; set; } = new();
}