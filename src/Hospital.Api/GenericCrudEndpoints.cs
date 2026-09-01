using System.Reflection;using Hospital.Application;using Hospital.Domain;using MediatR;
namespace Hospital.Api;
public static class GenericCrudEndpoints
{
 static readonly MethodInfo MapMethod=typeof(GenericCrudEndpoints).GetMethod(nameof(MapResource),BindingFlags.NonPublic|BindingFlags.Static)!;
 public static IEndpointRouteBuilder MapBusinessCrudResources(this IEndpointRouteBuilder endpoints){foreach(var resource in ResourceRegistry.All)MapMethod.MakeGenericMethod(resource.EntityType).Invoke(null,[endpoints,resource]);endpoints.MapGet("/api/v1/system/resources",()=>ResourceRegistry.All.Select(r=>new{r.Entity,r.Table,r.Route,r.Group,r.StoredProcedureBacked,Methods=new[]{"GET","GET_BY_ID","HEAD","POST","PUT","DELETE","OPTIONS"}})).WithTags("System").RequireAuthorization("HospitalAdministrator");return endpoints;}
 static void MapResource<TEntity>(IEndpointRouteBuilder endpoints,ResourceDefinition resource) where TEntity:Entity
 {
  var group=endpoints.MapGroup($"/api/v1/{resource.Route}").WithTags(resource.Group).RequireAuthorization();
  group.MapGet("/",async(int? pageNumber,int? pageSize,ISender sender,CancellationToken ct)=>Results.Ok(await sender.Send(new GetEntitiesQuery<TEntity>(pageNumber.GetValueOrDefault(1),pageSize.GetValueOrDefault(100)),ct))).WithName($"List{resource.Entity}");
  group.MapGet("/{id:guid}",async(Guid id,ISender sender,CancellationToken ct)=>Results.Ok(await sender.Send(new GetEntityByIdQuery<TEntity>(id),ct))).WithName($"Get{resource.Entity}");
  group.MapMethods("/{id:guid}",["HEAD"],async(Guid id,ISender sender,CancellationToken ct)=>{var entity=await sender.Send(new GetEntityByIdQuery<TEntity>(id),ct);return Results.Ok();}).WithName($"Head{resource.Entity}");
  group.MapPost("/",async(TEntity entity,ISender sender,CancellationToken ct)=>{var created=await sender.Send(new CreateEntityCommand<TEntity>(entity),ct);return Results.Created($"/api/v1/{resource.Route}/{created.Id}",created);}).WithName($"Create{resource.Entity}").RequireAuthorization("HospitalAdministrator");
  group.MapPut("/{id:guid}",async(Guid id,TEntity entity,ISender sender,CancellationToken ct)=>Results.Ok(await sender.Send(new UpdateEntityCommand<TEntity>(id,entity),ct))).WithName($"Update{resource.Entity}").RequireAuthorization("HospitalAdministrator");
  group.MapDelete("/{id:guid}",async(Guid id,ISender sender,CancellationToken ct)=>{await sender.Send(new DeleteEntityCommand<TEntity>(id),ct);return Results.NoContent();}).WithName($"Delete{resource.Entity}").RequireAuthorization("HospitalAdministrator");
  group.MapMethods("/",["OPTIONS"],(HttpContext context)=>{context.Response.Headers.Allow="GET,HEAD,POST,PUT,DELETE,OPTIONS";return Results.NoContent();}).WithName($"Options{resource.Entity}").AllowAnonymous();
 }
}
