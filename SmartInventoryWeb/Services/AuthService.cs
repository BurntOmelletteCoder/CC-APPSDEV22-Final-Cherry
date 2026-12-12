using System.Net.Http.Json;
using System.Net.Http.Headers;

namespace SmartInventoryWeb.Services;

public class AuthService
{
    private readonly HttpClient _http;

    public string Token { get; private set; } = "";
    public string FullName { get; private set; } = "";
    public string Role { get; private set; } = "";

    public bool IsLoggedIn => !string.IsNullOrEmpty(Token);

    public AuthService(HttpClient http)
    {
        _http = http;
    }

    public async Task<bool> Login(string email, string password)
    {
        var response = await _http.PostAsJsonAsync(
            "api/auth/login", new { email, password });

        if (!response.IsSuccessStatusCode)
        {
            return false;
        }

        var result = await response.Content
            .ReadFromJsonAsync<LoginResult>();

        if (result == null || string.IsNullOrEmpty(result.Token))
        {
            return false;
        }

        Token = result.Token;
        FullName = result.FullName;
        Role = result.Role;

        _http.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", Token);

        return true;
    }

    public async Task<bool> Register(
        string fullName, string email,
        string password, string confirmPassword)
    {
        var response = await _http.PostAsJsonAsync(
            "api/auth/register",
            new { fullName, email, password, confirmPassword });

        return response.IsSuccessStatusCode;
    }

    public void Logout()
    {
        Token = "";
        FullName = "";
        Role = "";

        _http.DefaultRequestHeaders.Authorization = null;
    }

    public class LoginResult
    {
        public string Token { get; set; } = "";
        public string FullName { get; set; } = "";
        public string Role { get; set; } = "";
    }
}