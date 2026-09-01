using Microsoft.AspNetCore;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using OpenIddict.Abstractions;
using OpenIddict.Server.AspNetCore;
using static OpenIddict.Abstractions.OpenIddictConstants;
namespace Hospital.Identity.Controllers;

public sealed class AuthorizationController(SignInManager<IdentityUser> signInManager, UserManager<IdentityUser> userManager) : Controller
{
    [HttpGet("~/connect/authorize"), HttpPost("~/connect/authorize")]
    public async Task<IActionResult> Authorize() { var request = HttpContext.GetOpenIddictServerRequest()!; var result = await HttpContext.AuthenticateAsync(IdentityConstants.ApplicationScheme); if (!result.Succeeded) return Challenge(new AuthenticationProperties { RedirectUri = Request.PathBase + Request.Path + QueryString.Create(Request.HasFormContentType ? Request.Form.ToList() : Request.Query.ToList()) }, IdentityConstants.ApplicationScheme); var user = await userManager.GetUserAsync(result.Principal!) ?? throw new InvalidOperationException(); var principal = await signInManager.CreateUserPrincipalAsync(user); principal.SetClaim(Claims.Subject, await userManager.GetUserIdAsync(user)); principal.SetScopes(request.GetScopes()); principal.SetResources("hospital.api"); foreach (var claim in principal.Claims) { string[] destinations = claim.Type is Claims.Name or Claims.Subject or Claims.Role ? new[] { Destinations.AccessToken, Destinations.IdentityToken } : new[] { Destinations.AccessToken }; claim.SetDestinations(destinations); } return SignIn(principal, OpenIddictServerAspNetCoreDefaults.AuthenticationScheme); }
    [HttpPost("~/connect/token")]
    public async Task<IActionResult> Token() { var request = HttpContext.GetOpenIddictServerRequest()!;IdentityUser? user;System.Security.Claims.ClaimsPrincipal? source=null;if(request.IsPasswordGrantType()){if(!HttpContext.RequestServices.GetRequiredService<IHostEnvironment>().IsDevelopment())return NotFound();user=await userManager.FindByEmailAsync(request.Username!);if(user==null||!await userManager.CheckPasswordAsync(user,request.Password!))return Forbid(OpenIddictServerAspNetCoreDefaults.AuthenticationScheme);}else if(request.IsAuthorizationCodeGrantType()||request.IsRefreshTokenGrantType()){var result=await HttpContext.AuthenticateAsync(OpenIddictServerAspNetCoreDefaults.AuthenticationScheme);source=result.Principal;user=await userManager.GetUserAsync(result.Principal!);}else return BadRequest();if(user==null||!await signInManager.CanSignInAsync(user))return Forbid(OpenIddictServerAspNetCoreDefaults.AuthenticationScheme);var principal=await signInManager.CreateUserPrincipalAsync(user);principal.SetClaim(Claims.Subject,await userManager.GetUserIdAsync(user));principal.SetScopes(source?.GetScopes()??request.GetScopes());principal.SetResources("hospital.api");foreach(var claim in principal.Claims)claim.SetDestinations(Destinations.AccessToken,Destinations.IdentityToken);return SignIn(principal,OpenIddictServerAspNetCoreDefaults.AuthenticationScheme); }
    [HttpGet("~/connect/logout"), HttpPost("~/connect/logout")]
    public async Task<IActionResult> Logout() { await signInManager.SignOutAsync(); return SignOut(new AuthenticationProperties { RedirectUri = "/" }, OpenIddictServerAspNetCoreDefaults.AuthenticationScheme); }
}
