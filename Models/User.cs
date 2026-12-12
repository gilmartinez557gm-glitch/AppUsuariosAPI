namespace AppUsuariosAPI.Models;

public sealed class LoginRequest
{
    public string username { get; set; } = string.Empty;
    public string password { get; set; } = string.Empty;
}

public sealed class LoginResponse
{
    public string? accessToken { get; set; }
    public string? refreshToken { get; set; }
    public int id { get; set; }
    public string? username { get; set; }
}

public sealed class UsersResponse
{
    public List<User> users { get; set; } = [];
}

public sealed class User
{
    public int id { get; set; }
    public string firstName { get; set; } = string.Empty;
    public string lastName { get; set; } = string.Empty;
    public string maidenName { get; set; } = string.Empty;
    public string email { get; set; } = string.Empty;
    public string phone { get; set; } = string.Empty;
    public string image { get; set; } = string.Empty;
    public string FullName => string.Join(" ", new[] { firstName, maidenName, lastName }.Where(s => !string.IsNullOrWhiteSpace(s)));
}
