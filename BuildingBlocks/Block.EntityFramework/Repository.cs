using Blocks.Domain.Entities;
using Microsoft.EntityFrameworkCore;

public class Repository<TEntity, TContext>(TContext dbContext)
    : IRepository<TEntity>
    where TEntity : class, IEntity
    where TContext : DbContext
{
    protected readonly DbSet<TEntity> _entity = dbContext.Set<TEntity>();

    public TContext Context => dbContext;
    public virtual DbSet<TEntity> Entity => _entity;
    public string? TableName => dbContext.Model.FindEntityType(typeof(TEntity))?.GetTableName();

    protected virtual IQueryable<TEntity> Query() => _entity;

    public virtual async Task<TEntity?> FindByIdAsync(int id)
        => await _entity.FindAsync(id);

    public virtual async Task<TEntity?> GetByIdAsync(int id)
        => await Query().SingleOrDefaultAsync(x => x.Id.Equals(id));

    public virtual async Task<TEntity> AddAsync(TEntity newEntity)
        => (await _entity.AddAsync(newEntity)).Entity;

    public virtual TEntity Update(TEntity updatedEntity)
        => _entity.Update(updatedEntity).Entity;

    public virtual void Remove(TEntity removedEntity)
        => _entity.Remove(removedEntity);

    public virtual async Task<bool> DeleteByIdAsync(int id)
        => await Query().Where(x => x.Id.Equals(id)).ExecuteDeleteAsync() > 0;

    public async Task<int> SaveChangesAsync(CancellationToken ct = default)
        => await dbContext.SaveChangesAsync(ct);
}