using Hospital.Domain;using MediatR;
namespace Hospital.Application;
public record GetEntitiesQuery<TEntity>(int PageNumber=1,int PageSize=100):IRequest<PagedResult<TEntity>> where TEntity:Entity;
public record GetEntityByIdQuery<TEntity>(Guid Id):IRequest<TEntity> where TEntity:Entity;
public record CreateEntityCommand<TEntity>(TEntity Entity):IRequest<TEntity> where TEntity:Entity;
public record UpdateEntityCommand<TEntity>(Guid Id,TEntity Entity):IRequest<TEntity> where TEntity:Entity;
public record DeleteEntityCommand<TEntity>(Guid Id):IRequest where TEntity:Entity;
public sealed class GenericCrudHandler<TEntity>(IRepository<TEntity,Guid> repository,IUnitOfWork uow):IRequestHandler<GetEntitiesQuery<TEntity>,PagedResult<TEntity>>,IRequestHandler<GetEntityByIdQuery<TEntity>,TEntity>,IRequestHandler<CreateEntityCommand<TEntity>,TEntity>,IRequestHandler<UpdateEntityCommand<TEntity>,TEntity>,IRequestHandler<DeleteEntityCommand<TEntity>> where TEntity:Entity
{
 public async Task<PagedResult<TEntity>> Handle(GetEntitiesQuery<TEntity> q,CancellationToken ct){var page=Math.Max(q.PageNumber,1);var size=Math.Clamp(q.PageSize,1,100);var all=await repository.GetAllAsync(ct);return new(all.Skip((page-1)*size).Take(size).ToList(),page,size,all.Count);}
 public async Task<TEntity> Handle(GetEntityByIdQuery<TEntity> q,CancellationToken ct)=>await repository.GetByIdAsync(q.Id,ct)??throw new NotFoundException($"{typeof(TEntity).Name} '{q.Id}' was not found.");
 public async Task<TEntity> Handle(CreateEntityCommand<TEntity> c,CancellationToken ct){c.Entity.Id=c.Entity.Id==Guid.Empty?Guid.NewGuid():c.Entity.Id;c.Entity.CreatedAt=DateTimeOffset.UtcNow;await repository.AddAsync(c.Entity,ct);await uow.SaveChangesAsync(ct);return c.Entity;}
 public async Task<TEntity> Handle(UpdateEntityCommand<TEntity> c,CancellationToken ct){var current=await repository.GetByIdAsync(c.Id,ct)??throw new NotFoundException($"{typeof(TEntity).Name} '{c.Id}' was not found.");foreach(var property in typeof(TEntity).GetProperties().Where(p=>p.CanRead&&p.CanWrite&&p.Name is not nameof(Entity.Id) and not nameof(Entity.CreatedAt)&&!typeof(System.Collections.IEnumerable).IsAssignableFrom(p.PropertyType)&&p.PropertyType!=typeof(string)))property.SetValue(current,property.GetValue(c.Entity));foreach(var property in typeof(TEntity).GetProperties().Where(p=>p.CanRead&&p.CanWrite&&p.PropertyType==typeof(string)&&p.Name is not nameof(Entity.Id)))property.SetValue(current,property.GetValue(c.Entity));current.UpdatedAt=DateTimeOffset.UtcNow;repository.Update(current);await uow.SaveChangesAsync(ct);return current;}
 public async Task Handle(DeleteEntityCommand<TEntity> c,CancellationToken ct){var current=await repository.GetByIdAsync(c.Id,ct)??throw new NotFoundException($"{typeof(TEntity).Name} '{c.Id}' was not found.");repository.Remove(current);await uow.SaveChangesAsync(ct);}
}
