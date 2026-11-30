namespace BarAPI.Models;

public static class Roles
{
    public const string SuperAdministrador = "SuperAdministrador";
    public const string Administrador = "Administrador";
    public const string Mesero = "Mesero";
    public const string Cajero = "Cajero";
    public const string Cliente = "Cliente";

    public static readonly string[] Todos =
    {
        SuperAdministrador,
        Administrador,
        Mesero,
        Cajero,
        Cliente
    };
}