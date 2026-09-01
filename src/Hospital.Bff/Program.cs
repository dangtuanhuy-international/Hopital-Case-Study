using System.Net.Http.Headers;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.OpenIdConnect;

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders(); builder.Logging.AddConsole();
builder.Services.AddAntiforgery(o => o.HeaderName = "X-CSRF-TOKEN");
builder.Services.AddHttpClient("api", c => c.BaseAddress = new Uri(builder.Configuration["ApiBaseUrl"]!));
builder.Services.AddAuthentication(o => { o.DefaultScheme = CookieAuthenticationDefaults.AuthenticationScheme; o.DefaultChallengeScheme = OpenIdConnectDefaults.AuthenticationScheme; })
    .AddCookie(o => { o.Cookie.Name = "__Host-HospitalBff"; o.Cookie.HttpOnly = true; o.Cookie.SecurePolicy = CookieSecurePolicy.Always; o.Cookie.SameSite = SameSiteMode.Lax; })
    .AddOpenIdConnect(o => { o.Authority = builder.Configuration["IdentityBaseUrl"]; o.RequireHttpsMetadata = !builder.Environment.IsDevelopment(); o.ClientId = "hospital-bff"; o.ClientSecret = builder.Configuration["Authentication:ClientSecret"]; o.ResponseType = "code"; o.UsePkce = true; o.SaveTokens = true; o.GetClaimsFromUserInfoEndpoint = false; o.Scope.Add("hospital.api"); o.Scope.Add("offline_access"); });
builder.Services.AddAuthorization();
var app = builder.Build();
app.UseHttpsRedirection(); app.UseAuthentication(); app.UseAuthorization();
app.Use(async (c, next) => { c.Response.Headers["X-Content-Type-Options"] = "nosniff"; c.Response.Headers["X-Frame-Options"] = "DENY"; await next(); });
app.MapGet("/", () => Results.Ok(new { service = "Hospital BFF" }));
app.MapGet("/bff/login", (string? returnUrl) => Results.Challenge(new AuthenticationProperties { RedirectUri = string.IsNullOrWhiteSpace(returnUrl) ? "/bff/profile" : returnUrl }, [OpenIdConnectDefaults.AuthenticationScheme]));
app.MapPost("/bff/logout", async (HttpContext c) => { await c.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme); await c.SignOutAsync(OpenIdConnectDefaults.AuthenticationScheme); }).RequireAuthorization();
app.MapGet("/bff/profile", (HttpContext c) => new { name = c.User.Identity?.Name, claims = c.User.Claims.Select(x => new { x.Type, x.Value }) }).RequireAuthorization();
app.MapGet("/bff/csrf", (HttpContext c, Microsoft.AspNetCore.Antiforgery.IAntiforgery a) => { var t = a.GetAndStoreTokens(c); return Results.Ok(new { token = t.RequestToken }); }).RequireAuthorization();
app.Map("/bff/api/{**path}", async (HttpContext c, IHttpClientFactory factory, Microsoft.AspNetCore.Antiforgery.IAntiforgery anti) => { if (!HttpMethods.IsGet(c.Request.Method) && !HttpMethods.IsHead(c.Request.Method) && !HttpMethods.IsOptions(c.Request.Method)) await anti.ValidateRequestAsync(c); var access = await c.GetTokenAsync("access_token"); var target = c.Request.RouteValues["path"]?.ToString() ?? ""; using var req = new HttpRequestMessage(new HttpMethod(c.Request.Method), target + c.Request.QueryString); if (access != null) req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", access); if (c.Request.ContentLength > 0) req.Content = new StreamContent(c.Request.Body); using var response = await factory.CreateClient("api").SendAsync(req, HttpCompletionOption.ResponseHeadersRead, c.RequestAborted); c.Response.StatusCode = (int)response.StatusCode; foreach (var h in response.Headers) c.Response.Headers[h.Key] = h.Value.ToArray(); await response.Content.CopyToAsync(c.Response.Body, c.RequestAborted); }).RequireAuthorization();
app.Run();
public partial class Program { }
