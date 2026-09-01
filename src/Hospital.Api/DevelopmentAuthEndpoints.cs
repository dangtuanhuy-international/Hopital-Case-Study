namespace Hospital.Api;
public sealed record DevelopmentTokenRequest(string Email,string Password);
public static class DevelopmentAuthEndpoints
{
 public static IEndpointRouteBuilder MapDevelopmentAuth(this IEndpointRouteBuilder endpoints,IConfiguration configuration){endpoints.MapPost("/api/dev/auth/token",async(DevelopmentTokenRequest request,IHttpClientFactory clients,CancellationToken ct)=>{var response=await clients.CreateClient().PostAsync($"{configuration["Authentication:Authority"]}/connect/token",new FormUrlEncodedContent(new Dictionary<string,string>{{"grant_type","password"},{"client_id","hospital-dev-token"},{"client_secret",configuration["Authentication:DevTokenClientSecret"] ?? throw new InvalidOperationException("Authentication:DevTokenClientSecret must be configured outside source control.")},{"username",request.Email},{"password",request.Password},{"scope","hospital.api profile email roles"}}),ct);var body=await response.Content.ReadAsStringAsync(ct);return Results.Content(body,"application/json",statusCode:(int)response.StatusCode);}).WithTags("Development Authentication").AllowAnonymous();return endpoints;}
}
