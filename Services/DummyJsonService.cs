using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using AppUsuariosAPI.Models;

namespace AppUsuariosAPI.Services;

public sealed class DummyJsonService
{
    private readonly HttpClient _http = new() { BaseAddress = new Uri("https://dummyjson.com/") };
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

    public static bool HasInternet => Connectivity.Current.NetworkAccess == NetworkAccess.Internet;

    private static void EnsureInternet()
    {
        if (!HasInternet) throw new InvalidOperationException("No hay conexión a Internet. Revisa tu conexión e inténtalo de nuevo.");
    }

    public async Task<LoginResponse> LoginAsync(string username, string password)
    {
        EnsureInternet();
        using var response = await _http.PostAsJsonAsync("auth/login", new LoginRequest { username = username, password = password });
        if (!response.IsSuccessStatusCode)
            throw new UnauthorizedAccessException("Usuario o contraseña incorrectos. Verifica tus credenciales.");
        return await response.Content.ReadFromJsonAsync<LoginResponse>(JsonOptions)
            ?? throw new InvalidOperationException("La respuesta de inicio de sesión no es válida.");
    }

    public async Task<User> GetProfileAsync(string token)
    {
        EnsureInternet();
        using var request = new HttpRequestMessage(HttpMethod.Get, "auth/me");
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        using var response = await _http.SendAsync(request);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<User>(JsonOptions)
            ?? throw new InvalidOperationException("No se pudo leer el perfil.");
    }

    public async Task<List<User>> GetUsersAsync()
    {
        EnsureInternet();
        var result = await _http.GetFromJsonAsync<UsersResponse>("users?limit=30", JsonOptions);
        return result?.users ?? [];
    }
}
