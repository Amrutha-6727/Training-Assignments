using Bajaj.Corporate.Events.Application.Contract;
using Microsoft.EntityFrameworkCore;

namespace Bajaj.Corporate.Events.Infrastructure.Repositories;

public sealed class EntityRepository<TEntity>(DbContext context) : IRepository<TEntity> where TEntity : class
{
    public Task<List<TEntity>> GetAllAsync(CancellationToken cancellationToken = default) =>
        context.Set<TEntity>().AsNoTracking().ToListAsync(cancellationToken);

    public Task<TEntity?> GetByIdAsync(int id, CancellationToken cancellationToken = default) =>
        context.Set<TEntity>().FindAsync([id], cancellationToken).AsTask();

    public async Task<TEntity> AddAsync(TEntity entity, CancellationToken cancellationToken = default)
    {
        await context.Set<TEntity>().AddAsync(entity, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);
        return entity;
    }

    public async Task<bool> UpdateAsync(int id, TEntity entity, CancellationToken cancellationToken = default)
    {
        var entityType = context.Model.FindEntityType(typeof(TEntity))
            ?? throw new InvalidOperationException($"No EF Core entity mapping exists for {typeof(TEntity).Name}.");
        var primaryKey = entityType.FindPrimaryKey()
            ?? throw new InvalidOperationException($"Entity {typeof(TEntity).Name} has no primary key.");
        if (primaryKey.Properties.Count != 1)
        {
            throw new InvalidOperationException($"Entity {typeof(TEntity).Name} must have a single-column primary key.");
        }

        var keyProperty = primaryKey.Properties[0];
        var existing = await context.Set<TEntity>().FindAsync([id], cancellationToken);
        if (existing is null)
        {
            return false;
        }

        context.Entry(existing).CurrentValues.SetValues(entity);
        context.Entry(existing).Property(keyProperty.Name).CurrentValue = id;
        await context.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var entity = await context.Set<TEntity>().FindAsync([id], cancellationToken);
        if (entity is null)
        {
            return false;
        }

        context.Set<TEntity>().Remove(entity);
        await context.SaveChangesAsync(cancellationToken);
        return true;
    }
}
