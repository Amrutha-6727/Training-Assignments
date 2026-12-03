using Asp.Versioning;
using Bajaj.Corporate.Events.Application.Contract;
using Microsoft.AspNetCore.Mvc;

namespace Bajaj.Corporate.Events.Api.Controllers.V1;

[ApiController]
[ApiVersion("1.0")]
public abstract class EntityControllerBase<TEntity>(IEntityService<TEntity> service) : ControllerBase
    where TEntity : class
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<TEntity>>> GetAll(CancellationToken cancellationToken) =>
        Ok(await service.GetAllAsync(cancellationToken));

    [HttpGet("{id:int}")]
    public async Task<ActionResult<TEntity>> GetById(int id, CancellationToken cancellationToken)
    {
        var entity = await service.GetByIdAsync(id, cancellationToken);
        return entity is null ? NotFound() : Ok(entity);
    }

    [HttpPost]
    public virtual async Task<ActionResult<TEntity>> Create([FromBody] TEntity entity, CancellationToken cancellationToken)
    {
        var created = await service.CreateAsync(entity, cancellationToken);
        var id = GetEntityId(created);
        return CreatedAtAction(nameof(GetById), new { version = "1.0", id }, created);
    }

    [HttpPut("{id:int}")]
    public virtual async Task<IActionResult> Update(int id, [FromBody] TEntity entity, CancellationToken cancellationToken)
    {
        return await service.UpdateAsync(id, entity, cancellationToken) ? NoContent() : NotFound();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        return await service.DeleteAsync(id, cancellationToken) ? NoContent() : NotFound();
    }

    private static int GetEntityId(TEntity entity)
    {
        var keyProperty = typeof(TEntity).GetProperties()
            .SingleOrDefault(property => property.Name == typeof(TEntity).Name + "Id")
            ?? typeof(TEntity).GetProperties().SingleOrDefault(property => property.Name == "RoleId")
            ?? throw new InvalidOperationException($"No conventional integer key was found for {typeof(TEntity).Name}.");

        return (int)(keyProperty.GetValue(entity)
            ?? throw new InvalidOperationException($"The key for {typeof(TEntity).Name} was not generated."));
    }
}
