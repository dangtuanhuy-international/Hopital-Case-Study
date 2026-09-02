using System.Net;
namespace Hospital.Admin.Desktop.Services;
public sealed class ApiException(HttpStatusCode? statusCode, string message, string? correlationId = null, IReadOnlyDictionary<string,string[]>? errors = null, Exception? inner = null) : Exception(message, inner)
{ public HttpStatusCode? StatusCode { get; } = statusCode; public string? CorrelationId { get; } = correlationId; public IReadOnlyDictionary<string,string[]> Errors { get; } = errors ?? new Dictionary<string,string[]>(); }
