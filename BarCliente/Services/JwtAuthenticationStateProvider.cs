using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.JSInterop;
using System.Security.Claims;
using System.Text.Json;

namespace BarCliente.Services;

public class JwtAuthenticationStateProvider
    : AuthenticationStateProvider
{
    private readonly IJSRuntime _js;

    public JwtAuthenticationStateProvider(IJSRuntime js)
    {
        _js = js;
    }

    public override async Task<AuthenticationState>
        GetAuthenticationStateAsync()
    {
        var anonimo = new AuthenticationState(
            new ClaimsPrincipal(new ClaimsIdentity()));

        var token = await _js.InvokeAsync<string?>(
            "localStorage.getItem", "token");

        if (string.IsNullOrWhiteSpace(token))
            return anonimo;

        try
        {
            var partes = token.Split('.');

            if (partes.Length != 3)
                return anonimo;

            var payload = partes[1]
                .Replace('-', '+')
                .Replace('_', '/');

            payload = payload.PadRight(
                (payload.Length + 3) / 4 * 4, '=');

            var bytes = Convert.FromBase64String(payload);

            using var json = JsonDocument.Parse(bytes);

            if (!json.RootElement.TryGetProperty("exp", out var exp)
                || exp.ValueKind != JsonValueKind.Number
                || !exp.TryGetInt64(out var expiracion)
                || expiracion <= DateTimeOffset.UtcNow.ToUnixTimeSeconds())
            {
                return anonimo;
            }

            var claims = new List<Claim>();

            foreach (var propiedad in json.RootElement.EnumerateObject())
            {
                var tipo = propiedad.Name switch
                {
                    "role" => ClaimTypes.Role,
                    "name" => ClaimTypes.Name,
                    "unique_name" => ClaimTypes.Name,
                    "sub" => ClaimTypes.NameIdentifier,
                    _ => propiedad.Name
                };

                if (propiedad.Value.ValueKind == JsonValueKind.Array)
                {
                    foreach (var valor in propiedad.Value.EnumerateArray())
                        claims.Add(new Claim(tipo, valor.ToString()));
                }
                else
                {
                    claims.Add(new Claim(
                        tipo, propiedad.Value.ToString()));
                }
            }

            var identidad = new ClaimsIdentity(claims, "jwt");

            return new AuthenticationState(
                new ClaimsPrincipal(identidad));
        }
        catch (FormatException)
        {
            return anonimo;
        }
        catch (JsonException)
        {
            return anonimo;
        }
    }

    public void ActualizarEstado()
    {
        NotifyAuthenticationStateChanged(
            GetAuthenticationStateAsync());
    }
}