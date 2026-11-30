using BarCliente.Models;
using Microsoft.JSInterop;
using System.Net.Http.Json;

namespace BarCliente.Services;

public class AuthService
{
    private readonly HttpClient _http;
    private readonly IJSRuntime _js;
    private readonly JwtAuthenticationStateProvider _authProvider;

    public AuthService(
        HttpClient http,
        IJSRuntime js,
        JwtAuthenticationStateProvider authProvider)
    {
        _http = http;
        _js = js;
        _authProvider = authProvider;
    }

    public async Task<bool> LoginAsync(LoginRequest request)
    {
        var respuesta = await _http.PostAsJsonAsync(
            "api/Auth/login", request);

        if (!respuesta.IsSuccessStatusCode)
            return false;

        var datos = await respuesta.Content
            .ReadFromJsonAsync<AuthResponse>();

        if (datos == null || string.IsNullOrWhiteSpace(datos.Token))
            return false;

        await _js.InvokeVoidAsync(
            "localStorage.setItem", "token", datos.Token);

        _authProvider.ActualizarEstado();

        return true;
    }

    public async Task LogoutAsync()
    {
        await _js.InvokeVoidAsync(
            "localStorage.removeItem", "token");

        _authProvider.ActualizarEstado();
    }
}