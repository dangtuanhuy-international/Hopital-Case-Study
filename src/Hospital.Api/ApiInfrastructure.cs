using System.Diagnostics;
using FluentValidation;
using Hospital.Application;
using Hospital.Domain;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
namespace Hospital.Api;

public sealed class ApiExceptionHandler(ILogger<ApiExceptionHandler> log) : IExceptionHandler { public async ValueTask<bool> TryHandleAsync(HttpContext c, Exception e, CancellationToken ct) { var (status, title) = e switch { NotFoundException => (404, "Resource not found"), ConflictException => (409, "Conflict"), ValidationException => (422, "Validation failed"), ForbiddenException => (403, "Forbidden"), BusinessRuleException => (422, "Business rule violation"), _ => (500, "Unexpected error") }; if (status == 500) log.LogError(e, "Unhandled request error"); var p = new ProblemDetails { Status = status, Title = title, Detail = status == 500 ? "An unexpected error occurred." : e.Message, Instance = c.Request.Path }; p.Extensions["correlationId"] = c.TraceIdentifier; if (e is ValidationException v) p.Extensions["errors"] = v.Errors.GroupBy(x => x.PropertyName).ToDictionary(g => g.Key, g => g.Select(x => x.ErrorMessage)); c.Response.StatusCode = status; await c.Response.WriteAsJsonAsync(p, ct); return true; } }
public sealed class CorrelationMiddleware(RequestDelegate next) { public async Task InvokeAsync(HttpContext c) { var id = c.Request.Headers["X-Correlation-ID"].FirstOrDefault() ?? Guid.NewGuid().ToString("N"); c.TraceIdentifier = id; c.Response.Headers["X-Correlation-ID"] = id; await next(c); } }
public sealed class RequestTimingMiddleware(RequestDelegate next, ILogger<RequestTimingMiddleware> log) { public async Task InvokeAsync(HttpContext c) { var sw = Stopwatch.StartNew(); await next(c); log.LogInformation("HTTP {Method} {Path} returned {StatusCode} in {ElapsedMs}ms correlation={CorrelationId}", c.Request.Method, c.Request.Path, c.Response.StatusCode, sw.ElapsedMilliseconds, c.TraceIdentifier); } }
public sealed class SecurityHeadersMiddleware(RequestDelegate next) { public async Task InvokeAsync(HttpContext c) { c.Response.Headers["X-Content-Type-Options"] = "nosniff"; c.Response.Headers["X-Frame-Options"] = "DENY"; c.Response.Headers["Referrer-Policy"] = "no-referrer"; await next(c); } }
