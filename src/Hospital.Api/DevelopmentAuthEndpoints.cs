using System.Text.Json;

namespace Hospital.Api;

public sealed record DevelopmentTokenRequest(string? Username, string? Email, string Password);

public static class DevelopmentAuthEndpoints
{
    public static IEndpointRouteBuilder MapDevelopmentAuth(this IEndpointRouteBuilder endpoints, IConfiguration configuration)
    {
        async Task<IResult> Token(DevelopmentTokenRequest request, IHttpClientFactory clients, CancellationToken ct)
        {
            var username = request.Username ?? request.Email;
            if (string.IsNullOrWhiteSpace(username)) return Results.BadRequest(new { error = "username_required" });
            using var response = await clients.CreateClient().PostAsync($"{configuration["Authentication:Authority"]}/connect/token", new FormUrlEncodedContent(new Dictionary<string, string>
            {
                ["grant_type"] = "password", ["client_id"] = "hospital-dev-token",
                ["client_secret"] = configuration["Authentication:DevTokenClientSecret"] ?? throw new InvalidOperationException("Authentication:DevTokenClientSecret is missing."),
                ["username"] = username, ["password"] = request.Password, ["scope"] = "hospital.api profile email roles"
            }), ct);
            var body = await response.Content.ReadAsStringAsync(ct);
            if (!response.IsSuccessStatusCode) return Results.Content(body, "application/json", statusCode: (int)response.StatusCode);
            using var json = JsonDocument.Parse(body); var root = json.RootElement;
            return Results.Ok(new
            {
                accessToken = root.GetProperty("access_token").GetString(), expiresIn = root.GetProperty("expires_in").GetInt32(),
                tokenType = root.GetProperty("token_type").GetString(), refreshToken = root.TryGetProperty("refresh_token", out var refresh) ? refresh.GetString() : null
            });
        }
        endpoints.MapPost("/api/dev/token", Token).WithTags("Development Authentication").AllowAnonymous();
        endpoints.MapPost("/api/dev/auth/token", Token).WithTags("Development Authentication").AllowAnonymous().ExcludeFromDescription();
        return endpoints;
    }
}
