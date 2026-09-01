using Hospital.Identity.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using OpenIddict.Abstractions;
using System.Security.Claims;
using static OpenIddict.Abstractions.OpenIddictConstants;

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders(); builder.Logging.AddConsole(); builder.Logging.AddDebug();
var connection = builder.Configuration.GetConnectionString("DefaultConnection")!;
builder.Services.AddDbContext<ApplicationDbContext>(o => { o.UseNpgsql(connection); o.UseOpenIddict(); });
builder.Services.AddDatabaseDeveloperPageExceptionFilter();
builder.Services.AddIdentity<IdentityUser, IdentityRole>(o => { o.SignIn.RequireConfirmedAccount = false; o.Password.RequiredLength = 12; })
    .AddEntityFrameworkStores<ApplicationDbContext>().AddDefaultTokenProviders().AddDefaultUI();
builder.Services.AddOpenIddict()
    .AddCore(o => o.UseEntityFrameworkCore().UseDbContext<ApplicationDbContext>())
    .AddServer(o =>
    {
        o.SetAuthorizationEndpointUris("connect/authorize").SetTokenEndpointUris("connect/token").SetLogoutEndpointUris("connect/logout");
        o.DisableAccessTokenEncryption();
        o.AllowAuthorizationCodeFlow().AllowRefreshTokenFlow().RequireProofKeyForCodeExchange(); if(builder.Environment.IsDevelopment())o.AllowPasswordFlow();
        o.RegisterScopes("hospital.api", "hospital.patient", "hospital.clinical", "hospital.billing", "hospital.admin", Scopes.OpenId, Scopes.Profile, Scopes.Email, Scopes.Roles, Scopes.OfflineAccess);
        if (builder.Environment.IsDevelopment()) o.AddEphemeralEncryptionKey().AddEphemeralSigningKey();
        else o.AddDevelopmentEncryptionCertificate().AddDevelopmentSigningCertificate();
        var aspnet = o.UseAspNetCore().EnableAuthorizationEndpointPassthrough().EnableTokenEndpointPassthrough().EnableLogoutEndpointPassthrough();
        if (builder.Environment.IsDevelopment()) aspnet.DisableTransportSecurityRequirement();
    });
builder.Services.AddControllersWithViews();
var app = builder.Build();
if (app.Environment.IsDevelopment()) app.UseMigrationsEndPoint(); else { app.UseExceptionHandler("/Home/Error"); app.UseHsts(); }
app.UseHttpsRedirection(); app.UseStaticFiles(); app.UseRouting(); app.UseAuthentication(); app.UseAuthorization();
app.MapControllerRoute("default", "{controller=Home}/{action=Index}/{id?}"); app.MapRazorPages();
await IdentitySeed.InitializeAsync(app.Services, app.Configuration); app.Run();
public partial class Program { }

public static class IdentitySeed
{
    public static async Task InitializeAsync(IServiceProvider root, IConfiguration config)
    {
        await using var scope = root.CreateAsyncScope(); var sp = scope.ServiceProvider;
        var db = sp.GetRequiredService<ApplicationDbContext>();
        if (db.Database.IsRelational() && (await db.Database.GetPendingMigrationsAsync()).Any()) await db.Database.MigrateAsync();
        var roles = sp.GetRequiredService<RoleManager<IdentityRole>>(); var users = sp.GetRequiredService<UserManager<IdentityUser>>();
        foreach (var role in new[] { "SuperAdmin", "HospitalAdmin", "Doctor", "Nurse", "Pharmacist", "LabTechnician", "Radiologist", "Receptionist", "Accountant", "Patient" })
            if (!await roles.RoleExistsAsync(role)) await roles.CreateAsync(new IdentityRole(role));
        var password = config["Seed:Password"] ?? throw new InvalidOperationException("Seed:Password must be configured outside source control.");
        foreach (var (email, role) in new[] { ("admin@hospital.local", "SuperAdmin"), ("doctor@hospital.local", "Doctor"), ("nurse@hospital.local", "Nurse"), ("pharmacist@hospital.local", "Pharmacist"), ("lab@hospital.local", "LabTechnician"), ("receptionist@hospital.local", "Receptionist"), ("accountant@hospital.local", "Accountant"), ("patient@hospital.local", "Patient") })
        { var user=await users.FindByEmailAsync(email);if(user is null){user=new IdentityUser{UserName=email,Email=email,EmailConfirmed=true};await users.CreateAsync(user,password);await users.AddToRoleAsync(user,role);}if(!(await users.GetClaimsAsync(user)).Any(c=>c.Type=="hospital"))await users.AddClaimAsync(user,new Claim("hospital","central")); }
        var superAdmin=await roles.FindByNameAsync("SuperAdmin");if(superAdmin!=null&&!(await roles.GetClaimsAsync(superAdmin)).Any())await roles.AddClaimAsync(superAdmin,new Claim("permission","hospital.admin"));
        var apps = sp.GetRequiredService<IOpenIddictApplicationManager>();
        if (await apps.FindByClientIdAsync("hospital-bff") is null) await apps.CreateAsync(new OpenIddictApplicationDescriptor
        {
            ClientId = "hospital-bff",
            ClientSecret = config["Authentication:BffClientSecret"] ?? throw new InvalidOperationException("Authentication:BffClientSecret must be configured outside source control."),
            DisplayName = "Hospital BFF",
            ConsentType = ConsentTypes.Implicit,
            RedirectUris = { new("https://localhost:7003/signin-oidc") },
            PostLogoutRedirectUris = { new("https://localhost:7003/signout-callback-oidc") },
            Permissions = { Permissions.Endpoints.Authorization, Permissions.Endpoints.Token, Permissions.Endpoints.Logout, Permissions.GrantTypes.AuthorizationCode, Permissions.GrantTypes.RefreshToken, Permissions.ResponseTypes.Code, Permissions.Prefixes.Scope + "hospital.api", Permissions.Scopes.Profile, Permissions.Scopes.Email, Permissions.Scopes.Roles }
        });
        if (await apps.FindByClientIdAsync("hospital-swagger") is null) await apps.CreateAsync(new OpenIddictApplicationDescriptor
        {
            ClientId = "hospital-swagger",
            DisplayName = "Swagger",
            ConsentType = ConsentTypes.Implicit,
            RedirectUris = { new("https://localhost:7002/swagger/oauth2-redirect.html") },
            Permissions = { Permissions.Endpoints.Authorization, Permissions.Endpoints.Token, Permissions.GrantTypes.AuthorizationCode, Permissions.ResponseTypes.Code, Permissions.Prefixes.Scope + "hospital.api" },
            Requirements = { Requirements.Features.ProofKeyForCodeExchange }
        });
        if(sp.GetRequiredService<IHostEnvironment>().IsDevelopment()&&await apps.FindByClientIdAsync("hospital-dev-token") is null)await apps.CreateAsync(new OpenIddictApplicationDescriptor{ClientId="hospital-dev-token",ClientSecret=config["Authentication:DevTokenClientSecret"] ?? throw new InvalidOperationException("Authentication:DevTokenClientSecret must be configured outside source control."),DisplayName="Development token helper",Permissions={Permissions.Endpoints.Token,Permissions.GrantTypes.Password,Permissions.GrantTypes.RefreshToken,Permissions.Prefixes.Scope+"hospital.api",Permissions.Scopes.Roles,Permissions.Scopes.Email,Permissions.Scopes.Profile}});
        var scopes=sp.GetRequiredService<IOpenIddictScopeManager>();foreach(var name in new[]{"hospital.api","hospital.patient","hospital.clinical","hospital.billing","hospital.admin"})if(await scopes.FindByNameAsync(name) is null)await scopes.CreateAsync(new OpenIddictScopeDescriptor{Name=name,DisplayName=name,Resources={"hospital.api"}});
        await VerifyAsync(db, sp.GetRequiredService<ILoggerFactory>().CreateLogger("IdentitySeedVerifier"));
    }

    static async Task VerifyAsync(ApplicationDbContext db, ILogger logger)
    {
        string[] required = ["AspNetUsers", "AspNetRoles", "AspNetUserRoles", "AspNetUserClaims", "AspNetRoleClaims", "OpenIddictApplications", "OpenIddictScopes"];
        var intentional = new Dictionary<string, string> { ["AspNetUserLogins"] = "created by external identity providers", ["AspNetUserTokens"] = "created by reset/2FA flows", ["OpenIddictAuthorizations"] = "created by interactive grants", ["OpenIddictTokens"] = "created by live token grants" };
        var connection = db.Database.GetDbConnection();
        if (connection.State != System.Data.ConnectionState.Open) await connection.OpenAsync();
        foreach (var table in required)
        {
            await using var command = connection.CreateCommand(); command.CommandText = $"select count(*) from \"{table}\"";
            var count = Convert.ToInt64(await command.ExecuteScalarAsync());
            if (count == 0) throw new InvalidOperationException($"Identity seed coverage failed: {table} is empty.");
            logger.LogInformation("Identity seed coverage {Table} {Count}", table, count);
        }
        foreach (var item in intentional) logger.LogInformation("Identity seed exclusion {Table}: {Reason}", item.Key, item.Value);
    }
}
