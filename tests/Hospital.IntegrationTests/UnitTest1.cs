using System.Net;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Logging;
using Microsoft.AspNetCore.Hosting;
namespace Hospital.IntegrationTests;

public sealed class ApiSecurityTests : IClassFixture<WebApplicationFactory<Program>>
{
    readonly HttpClient client;
    public ApiSecurityTests(WebApplicationFactory<Program> factory) => client = factory.WithWebHostBuilder(builder => builder.ConfigureLogging(logging => logging.ClearProviders().AddConsole())).CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false });
    [Fact] public async Task Protected_patient_search_requires_token() => (await client.GetAsync("/api/v1/patients")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    [Fact] public async Task Patient_options_is_anonymous_and_advertises_methods() { var response = await client.SendAsync(new HttpRequestMessage(HttpMethod.Options, "/api/v1/patients")); response.StatusCode.Should().Be(HttpStatusCode.NoContent); string.Join(',', response.Content.Headers.GetValues("Allow")).Should().Contain("POST"); }
    [Fact] public async Task Liveness_is_public() => (await client.GetAsync("/health/live")).StatusCode.Should().Be(HttpStatusCode.OK);
}
