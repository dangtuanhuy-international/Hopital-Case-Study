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
builder.Services.AddCors(o => o.AddPolicy("ReactPortals", p => p.WithOrigins("http://localhost:5173", "http://localhost:5174").AllowAnyHeader().AllowAnyMethod().AllowCredentials()));
var app = builder.Build();
if (app.Environment.IsDevelopment()) app.UseMigrationsEndPoint(); else { app.UseExceptionHandler("/Home/Error"); app.UseHsts(); }
app.UseHttpsRedirection(); app.UseStaticFiles(); app.UseRouting(); app.UseCors("ReactPortals"); app.UseAuthentication(); app.UseAuthorization();
app.MapControllerRoute("default", "{controller=Home}/{action=Index}/{id?}"); app.MapRazorPages();
if (app.Environment.IsDevelopment()) await IdentitySeed.InitializeAsync(app.Services, app.Configuration); app.Run();
public partial class Program { }

public static class IdentitySeed
{
    public static async Task InitializeAsync(IServiceProvider root, IConfiguration config)
    {
        await using var scope = root.CreateAsyncScope(); var sp = scope.ServiceProvider;
        var db = sp.GetRequiredService<ApplicationDbContext>();
        if (db.Database.IsRelational() && (await db.Database.GetPendingMigrationsAsync()).Any()) await db.Database.MigrateAsync();
        var roles = sp.GetRequiredService<RoleManager<IdentityRole>>(); var users = sp.GetRequiredService<UserManager<IdentityUser>>();
        foreach (var role in new[] { "Admin", "SuperAdmin", "HospitalAdmin", "User", "APIUser", "Doctor", "Nurse", "Pharmacist", "LabTechnician", "Radiologist", "Receptionist", "Accountant", "Patient" })
            if (!await roles.RoleExistsAsync(role)) await roles.CreateAsync(new IdentityRole(role));
        var developmentUsers = new[]
        {
            (Email: "admin@hospital.local", Password: "Admin@123456", Roles: new[] { "Admin", "SuperAdmin" }, Permission: "hospital.admin"),
            (Email: "user@hospital.local", Password: "User@1234567", Roles: new[] { "User", "Patient" }, Permission: "hospital.user"),
            (Email: "apitest@hospital.local", Password: "ApiTest@123456", Roles: new[] { "APIUser", "User" }, Permission: "hospital.api")
        };
        foreach (var seed in developmentUsers)
        {
            var user = await users.FindByEmailAsync(seed.Email);
            if (user is null)
            {
                user = new IdentityUser { UserName = seed.Email, Email = seed.Email, EmailConfirmed = true };
                var created = await users.CreateAsync(user, seed.Password);
                if (!created.Succeeded) throw new InvalidOperationException($"Could not seed {seed.Email}: {string.Join("; ", created.Errors.Select(e => e.Description))}");
            }
            else if (!await users.CheckPasswordAsync(user, seed.Password))
            {
                if (await users.HasPasswordAsync(user)) await users.RemovePasswordAsync(user);
                var passwordUpdated = await users.AddPasswordAsync(user, seed.Password);
                if (!passwordUpdated.Succeeded) throw new InvalidOperationException($"Could not update the Development password for {seed.Email}.");
            }
            foreach (var role in seed.Roles) if (!await users.IsInRoleAsync(user, role)) await users.AddToRoleAsync(user, role);
            var claims = await users.GetClaimsAsync(user);
            if (!claims.Any(c => c.Type == "hospital" && c.Value == "central")) await users.AddClaimAsync(user, new Claim("hospital", "central"));
            if (!claims.Any(c => c.Type == "permission" && c.Value == seed.Permission)) await users.AddClaimAsync(user, new Claim("permission", seed.Permission));
        }
        var superAdmin=await roles.FindByNameAsync("SuperAdmin");if(superAdmin!=null&&!(await roles.GetClaimsAsync(superAdmin)).Any(c=>c.Type=="permission"&&c.Value=="hospital.admin"))await roles.AddClaimAsync(superAdmin,new Claim("permission","hospital.admin"));
        var apps = sp.GetRequiredService<IOpenIddictApplicationManager>();
        var bffDescriptor = new OpenIddictApplicationDescriptor
        {
            ClientId = "hospital-bff",
            ClientSecret = config["Authentication:BffClientSecret"] ?? throw new InvalidOperationException("Authentication:BffClientSecret must be configured outside source control."),
            ClientType = ClientTypes.Confidential,
            DisplayName = "Hospital BFF",
            ConsentType = ConsentTypes.Implicit,
            RedirectUris = { new("https://localhost:7003/signin-oidc") },
            PostLogoutRedirectUris = { new("https://localhost:7003/signout-callback-oidc") },
            Permissions = { Permissions.Endpoints.Authorization, Permissions.Endpoints.Token, Permissions.Endpoints.Logout, Permissions.GrantTypes.AuthorizationCode, Permissions.GrantTypes.RefreshToken, Permissions.ResponseTypes.Code, Permissions.Prefixes.Scope + "hospital.api", Permissions.Scopes.Profile, Permissions.Scopes.Email, Permissions.Scopes.Roles, Permissions.Prefixes.Scope + Scopes.OfflineAccess },
            Requirements = { Requirements.Features.ProofKeyForCodeExchange }
        };
        var bff = await apps.FindByClientIdAsync("hospital-bff"); if (bff is null) await apps.CreateAsync(bffDescriptor); else await apps.UpdateAsync(bff, bffDescriptor);
        var swaggerDescriptor = new OpenIddictApplicationDescriptor
        {
            ClientId = "hospital-swagger",
            ClientType = ClientTypes.Public,
            DisplayName = "Swagger",
            ConsentType = ConsentTypes.Implicit,
            RedirectUris = { new("https://localhost:7002/swagger/oauth2-redirect.html") },
            Permissions = { Permissions.Endpoints.Authorization, Permissions.Endpoints.Token, Permissions.GrantTypes.AuthorizationCode, Permissions.ResponseTypes.Code, Permissions.Prefixes.Scope + "hospital.api", Permissions.Prefixes.Scope + "hospital.patient", Permissions.Prefixes.Scope + "hospital.clinical", Permissions.Prefixes.Scope + "hospital.billing", Permissions.Prefixes.Scope + "hospital.admin", Permissions.Scopes.Profile, Permissions.Scopes.Email, Permissions.Scopes.Roles },
            Requirements = { Requirements.Features.ProofKeyForCodeExchange }
        };
        var swagger = await apps.FindByClientIdAsync("hospital-swagger"); if (swagger is null) await apps.CreateAsync(swaggerDescriptor); else await apps.UpdateAsync(swagger, swaggerDescriptor);
        var devDescriptor=new OpenIddictApplicationDescriptor{ClientId="hospital-dev-token",ClientSecret=config["Authentication:DevTokenClientSecret"] ?? throw new InvalidOperationException("Authentication:DevTokenClientSecret must be configured outside source control."),ClientType=ClientTypes.Confidential,DisplayName="Development token helper",Permissions={Permissions.Endpoints.Token,Permissions.GrantTypes.Password,Permissions.GrantTypes.RefreshToken,Permissions.Prefixes.Scope+"hospital.api",Permissions.Scopes.Roles,Permissions.Scopes.Email,Permissions.Scopes.Profile}};
        var devClient=await apps.FindByClientIdAsync("hospital-dev-token");if(devClient is null)await apps.CreateAsync(devDescriptor);else await apps.UpdateAsync(devClient,devDescriptor);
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
