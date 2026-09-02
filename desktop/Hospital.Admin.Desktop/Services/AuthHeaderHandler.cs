using System.Net;
using System.Net.Http.Headers;
using Microsoft.Extensions.Logging;
namespace Hospital.Admin.Desktop.Services;
public sealed class AuthHeaderHandler(TokenStore tokens, SessionEvents events, ILogger<AuthHeaderHandler> log) : DelegatingHandler
{
    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken ct)
    {
        request.Headers.TryAddWithoutValidation("X-Correlation-ID", Guid.NewGuid().ToString("N"));
        if (!string.IsNullOrWhiteSpace(tokens.AccessToken)) request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", tokens.AccessToken);
        try { var response = await base.SendAsync(request, ct); if (response.StatusCode == HttpStatusCode.Unauthorized) { log.LogWarning("API returned 401 for {Method} {Path}", request.Method, request.RequestUri); events.RaiseUnauthorized(); } return response; }
        catch (HttpRequestException ex) { log.LogWarning(ex, "API unavailable for {Path}", request.RequestUri); throw new ApiException(null, "Cannot connect to the hospital server. Check that the API is running and try again.", inner: ex); }
        catch (TaskCanceledException ex) when (!ct.IsCancellationRequested) { throw new ApiException(null, "The server request timed out.", inner: ex); }
    }
}
