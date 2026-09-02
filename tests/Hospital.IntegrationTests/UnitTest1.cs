using System.Net;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Logging;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using System.Security.Claims;
using System.Text.Encodings.Web;
namespace Hospital.IntegrationTests;

public sealed class ApiSecurityTests : IClassFixture<WebApplicationFactory<Program>>
{
    readonly HttpClient client;
    public ApiSecurityTests(WebApplicationFactory<Program> factory) => client = factory.WithWebHostBuilder(builder => builder.ConfigureLogging(logging => logging.ClearProviders().AddConsole())).CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false });
    [Fact] public async Task Protected_patient_search_requires_token() => (await client.GetAsync("/api/v1/patients")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    [Fact] public async Task Patient_options_is_anonymous_and_advertises_methods() { var response = await client.SendAsync(new HttpRequestMessage(HttpMethod.Options, "/api/v1/patients")); response.StatusCode.Should().Be(HttpStatusCode.NoContent); string.Join(',', response.Content.Headers.GetValues("Allow")).Should().Contain("POST"); }
    [Fact] public async Task Liveness_is_public() => (await client.GetAsync("/health/live")).StatusCode.Should().Be(HttpStatusCode.OK);
}

public sealed class ApiAuthorizationTests
{
    static HttpClient Client(string role) => new WebApplicationFactory<Program>().WithWebHostBuilder(builder =>
    {
        builder.UseEnvironment("Production");
        builder.ConfigureServices(services => services.AddAuthentication(options => { options.DefaultAuthenticateScheme="Test";options.DefaultChallengeScheme="Test";options.DefaultForbidScheme="Test"; }).AddScheme<AuthenticationSchemeOptions, TestAuthHandler>("Test", o => { }));
    }).CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false });

    [Fact] public async Task Authenticated_user_can_call_user_endpoint() { using var client=Client("User");client.DefaultRequestHeaders.Add("X-Test-Role","User");(await client.GetAsync("/api/v1/auth/me")).StatusCode.Should().Be(HttpStatusCode.OK); }
    [Fact] public async Task Admin_can_call_admin_endpoint() { using var client=Client("Admin");client.DefaultRequestHeaders.Add("X-Test-Role","Admin");(await client.GetAsync("/api/v1/auth/admin-check")).StatusCode.Should().Be(HttpStatusCode.OK); }
    [Fact] public async Task User_is_forbidden_from_admin_endpoint() { using var client=Client("User");client.DefaultRequestHeaders.Add("X-Test-Role","User");(await client.GetAsync("/api/v1/auth/admin-check")).StatusCode.Should().Be(HttpStatusCode.Forbidden); }
}

public sealed class TestAuthHandler(IOptionsMonitor<AuthenticationSchemeOptions> options, ILoggerFactory logger, UrlEncoder encoder) : AuthenticationHandler<AuthenticationSchemeOptions>(options, logger, encoder)
{
    protected override Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        var role=Request.Headers["X-Test-Role"].FirstOrDefault();if(string.IsNullOrWhiteSpace(role))return Task.FromResult(AuthenticateResult.NoResult());
        Claim[] claims=[new(ClaimTypes.Name,"integration@hospital.local"),new(ClaimTypes.Role,role)];
        return Task.FromResult(AuthenticateResult.Success(new AuthenticationTicket(new ClaimsPrincipal(new ClaimsIdentity(claims,Scheme.Name)),Scheme.Name)));
    }
}
