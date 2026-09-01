using System.Security.Claims;using Microsoft.AspNetCore.Authorization;using Microsoft.AspNetCore.Identity;using Microsoft.AspNetCore.Mvc;
namespace Hospital.Identity.Controllers;
[ApiController,Route("api/v1/users"),Authorize(Roles="SuperAdmin,HospitalAdmin")]
public sealed class UsersController(UserManager<IdentityUser> users):ControllerBase
{
 [HttpGet]public IActionResult Get()=>Ok(users.Users.Select(u=>new{u.Id,u.Email,u.UserName,u.EmailConfirmed,u.LockoutEnd}));
 [HttpGet("{id}")]public async Task<IActionResult>Get(string id)=>await users.FindByIdAsync(id)is{}u?Ok(new{u.Id,u.Email,u.UserName,u.EmailConfirmed,Roles=await users.GetRolesAsync(u),Claims=await users.GetClaimsAsync(u)}):NotFound();
 [HttpPost]public async Task<IActionResult>Create(CreateUserRequest r){var u=new IdentityUser{UserName=r.Email,Email=r.Email,EmailConfirmed=true};var result=await users.CreateAsync(u,r.Password);if(!result.Succeeded)return ValidationProblem(new ValidationProblemDetails(result.Errors.GroupBy(x=>x.Code).ToDictionary(g=>g.Key,g=>g.Select(x=>x.Description).ToArray())));return CreatedAtAction(nameof(Get),new{id=u.Id},new{u.Id,u.Email});}
 [HttpPut("{id}")]public async Task<IActionResult>Update(string id,UpdateUserRequest r){var u=await users.FindByIdAsync(id);if(u==null)return NotFound();u.Email=r.Email;u.UserName=r.Email;u.EmailConfirmed=r.EmailConfirmed;var result=await users.UpdateAsync(u);return result.Succeeded?Ok(new{u.Id,u.Email}):BadRequest(result.Errors);}
 [HttpDelete("{id}")]public async Task<IActionResult>Delete(string id){var u=await users.FindByIdAsync(id);if(u==null)return NotFound();await users.SetLockoutEndDateAsync(u,DateTimeOffset.MaxValue);return NoContent();}
 [HttpGet("{id}/roles")]public async Task<IActionResult>Roles(string id)=>await users.FindByIdAsync(id)is{}u?Ok(await users.GetRolesAsync(u)):NotFound();
 [HttpPost("{id}/roles/{role}")]public async Task<IActionResult>AssignRole(string id,string role){var u=await users.FindByIdAsync(id);if(u==null)return NotFound();var result=await users.AddToRoleAsync(u,role);return result.Succeeded?NoContent():BadRequest(result.Errors);}
 [HttpDelete("{id}/roles/{role}")]public async Task<IActionResult>RemoveRole(string id,string role){var u=await users.FindByIdAsync(id);if(u==null)return NotFound();await users.RemoveFromRoleAsync(u,role);return NoContent();}
 [HttpGet("{id}/claims")]public async Task<IActionResult>Claims(string id)=>await users.FindByIdAsync(id)is{}u?Ok(await users.GetClaimsAsync(u)):NotFound();
 [HttpPost("{id}/claims")]public async Task<IActionResult>AddClaim(string id,ClaimRequest r){var u=await users.FindByIdAsync(id);if(u==null)return NotFound();await users.AddClaimAsync(u,new Claim(r.Type,r.Value));return NoContent();}
}
[ApiController,Route("api/v1/roles"),Authorize(Roles="SuperAdmin,HospitalAdmin")]
public sealed class RolesController(RoleManager<IdentityRole> roles):ControllerBase{[HttpGet]public IActionResult Get()=>Ok(roles.Roles.Select(r=>new{r.Id,r.Name}));[HttpPost]public async Task<IActionResult>Create(CreateRoleRequest r){var role=new IdentityRole(r.Name);var result=await roles.CreateAsync(role);return result.Succeeded?Created("/api/v1/roles",new{role.Id,role.Name}):BadRequest(result.Errors);}}
public sealed record CreateUserRequest(string Email,string Password);public sealed record UpdateUserRequest(string Email,bool EmailConfirmed);public sealed record ClaimRequest(string Type,string Value);public sealed record CreateRoleRequest(string Name);
