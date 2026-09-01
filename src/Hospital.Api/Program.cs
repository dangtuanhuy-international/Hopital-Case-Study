using System.Text.Json.Serialization;
using Asp.Versioning;
using Hospital.Api;
using Hospital.Application;
using Hospital.Infrastructure;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders(); builder.Logging.AddConsole(); builder.Logging.AddDebug();
builder.Services.AddApplication(); builder.Services.AddInfrastructure(builder.Configuration); builder.Services.AddHttpClient();
builder.Services.AddProblemDetails(); builder.Services.AddExceptionHandler<ApiExceptionHandler>(); builder.Services.AddHostedService<DatabaseInitializer>(); builder.Services.AddEndpointsApiExplorer();
builder.Services.AddControllers().AddJsonOptions(o => o.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));
builder.Services.AddApiVersioning(o => { o.DefaultApiVersion = new ApiVersion(1); o.AssumeDefaultVersionWhenUnspecified = true; o.ReportApiVersions = true; }).AddMvc().AddApiExplorer(o => o.GroupNameFormat = "'v'VVV");
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(o => { o.Authority = builder.Configuration["Authentication:Authority"]; o.Audience = "hospital.api"; o.RequireHttpsMetadata = !builder.Environment.IsDevelopment(); o.TokenValidationParameters = new TokenValidationParameters { ValidateAudience = true, ValidAudience = "hospital.api", NameClaimType = System.Security.Claims.ClaimTypes.Name, RoleClaimType = System.Security.Claims.ClaimTypes.Role }; });
builder.Services.AddAuthorization(o => { o.AddPolicy("DoctorOnly", p => p.RequireRole("Doctor")); o.AddPolicy("ClinicalStaff", p => p.RequireRole("Doctor", "Nurse", "LabTechnician", "Radiologist")); o.AddPolicy("BillingStaff", p => p.RequireRole("Accountant", "HospitalAdmin", "SuperAdmin")); o.AddPolicy("HospitalAdministrator", p => p.RequireRole("HospitalAdmin", "SuperAdmin")); });
builder.Services.AddCors(o => o.AddPolicy("development", p => p.WithOrigins(builder.Configuration.GetSection("Cors:Origins").Get<string[]>() ?? ["https://localhost:7003"]).AllowAnyHeader().AllowAnyMethod().AllowCredentials()));
builder.Services.AddSwaggerGen(o => { o.SwaggerDoc("v1", new OpenApiInfo { Title = "Hospital Management API", Version = "v1" }); o.AddSecurityDefinition("oauth2", new OpenApiSecurityScheme { Type = SecuritySchemeType.OAuth2, Flows = new OpenApiOAuthFlows { AuthorizationCode = new OpenApiOAuthFlow { AuthorizationUrl = new Uri($"{builder.Configuration["Authentication:Authority"]}/connect/authorize"), TokenUrl = new Uri($"{builder.Configuration["Authentication:Authority"]}/connect/token"), Scopes = new Dictionary<string, string> { { "hospital.api", "Hospital API" }, { "hospital.patient", "Patient data" }, { "hospital.clinical", "Clinical data" }, { "hospital.billing", "Billing data" } } } } }); o.AddSecurityDefinition("Bearer",new OpenApiSecurityScheme{Type=SecuritySchemeType.Http,Scheme="bearer",BearerFormat="JWT",Description="Paste a token from POST /api/dev/auth/token"}); });
var app = builder.Build(); app.UseExceptionHandler(); app.UseMiddleware<CorrelationMiddleware>(); app.UseMiddleware<RequestTimingMiddleware>(); app.UseMiddleware<SecurityHeadersMiddleware>(); if (app.Environment.IsDevelopment()) { app.UseSwagger(); app.UseSwaggerUI(o => { o.SwaggerEndpoint("/swagger/v1/swagger.json", "Hospital API v1"); o.OAuthClientId("hospital-swagger"); o.OAuthUsePkce(); }); app.UseCors("development");app.MapDevelopmentAuth(builder.Configuration); }
app.UseHttpsRedirection(); app.UseAuthentication(); app.UseAuthorization(); app.MapControllers(); app.MapBusinessCrudResources(); app.MapStoredProcedureWorkflows(); app.MapHealthChecks("/health"); app.MapHealthChecks("/health/ready"); app.MapGet("/health/live", () => Results.Ok(new { status = "live" })); app.Run();
public partial class Program { }
