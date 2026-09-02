using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
namespace Hospital.Admin.Desktop.Services;
public interface IAuthenticationService { Task LoginAsync(string username, string password, CancellationToken ct = default); Task<bool> RefreshAsync(CancellationToken ct = default); void Logout(); }
public sealed class AuthenticationService(IHttpClientFactory clients, TokenStore tokens) : IAuthenticationService
{
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web);
    public async Task LoginAsync(string username, string password, CancellationToken ct = default)
    {
        using var client = clients.CreateClient("HospitalApi"); using var response = await client.PostAsJsonAsync("api/dev/token", new { username, password }, Json, ct);
        if (!response.IsSuccessStatusCode) throw await HospitalApi.CreateExceptionAsync(response, ct, response.StatusCode == System.Net.HttpStatusCode.Unauthorized ? "Invalid email or password." : null);
        var token = await response.Content.ReadFromJsonAsync<TokenResponse>(Json, ct) ?? throw new ApiException(response.StatusCode, "The authentication response was malformed.");
        if (string.IsNullOrWhiteSpace(token.AccessToken)) throw new ApiException(response.StatusCode, "The authentication response did not contain an access token.");
        tokens.Set(token.AccessToken, token.RefreshToken, token.ExpiresIn);
    }
    public Task<bool> RefreshAsync(CancellationToken ct = default) => Task.FromResult(false); // Dev helper does not expose a refresh exchange.
    public void Logout() => tokens.Clear();
    private sealed record TokenResponse([property:JsonPropertyName("accessToken")] string AccessToken, [property:JsonPropertyName("refreshToken")] string? RefreshToken, [property:JsonPropertyName("expiresIn")] int ExpiresIn);
}
