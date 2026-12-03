using Bajaj.Corporate.Events.Application.Contract;

namespace Bajaj.Corporate.Events.Application.Service;

public sealed class EntityService<TEntity>(IRepository<TEntity> repository) : IEntityService<TEntity>
    where TEntity : class
{
    public Task<List<TEntity>> GetAllAsync(CancellationToken cancellationToken = default) =>
        repository.GetAllAsync(cancellationToken);

    public Task<TEntity?> GetByIdAsync(int id, CancellationToken cancellationToken = default) =>
        repository.GetByIdAsync(id, cancellationToken);

    public Task<TEntity> CreateAsync(TEntity entity, CancellationToken cancellationToken = default) =>
        repository.AddAsync(entity, cancellationToken);

    public Task<bool> UpdateAsync(int id, TEntity entity, CancellationToken cancellationToken = default) =>
        repository.UpdateAsync(id, entity, cancellationToken);

    public Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default) =>
        repository.DeleteAsync(id, cancellationToken);
}
