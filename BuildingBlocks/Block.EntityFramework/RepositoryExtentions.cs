using Blocks.Domain.Entities;
using Blocks.Exceptions.SharedFilters;
using Microsoft.EntityFrameworkCore;

namespace Blocks.EntityFramework;

public static class RepositoryExtentions
{
    public static async Task<TEntity>
        FindByIdOrThrowAsync<TEntity, TContext>(this Repository<TEntity, TContext> repository, int id)
        where TContext : DbContext
        where TEntity : class, IEntity
    {
        var entity = await repository.FindByIdAsync(id);

        return entity is null ? throw new NotFoundException($"{typeof(TEntity).Name} not found") : (TEntity)entity;
    }

}
