using Microsoft.EntityFrameworkCore;
using SoundWave.Platform.u202321510.Shared.Domain.Repositories;
using SoundWave.Platform.u202321510.Shared.Infrastructure.Persistence.EFC.Configuration;

namespace SoundWave.Platform.u202321510.Shared.Infrastructure.Persistence.EFC.Repositories;

public class BaseRepository<TEntity>(AppDbContext appDbContext): IBaseRepository<TEntity> where TEntity : class
{
    
    /// <summary>
    ///     Asynchronously adds a new entity to the repository.
    /// </summary>
    /// <param name="entity">The entity to add.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    public async Task AddAsync(TEntity entity)
    {
        await appDbContext.Set<TEntity>().AddAsync(entity);
    }

    /// <summary>
    ///     Asynchronously finds an entity by its identifier.
    /// </summary>
    /// <param name="id">The identifier of the entity.</param>
    /// <returns>A task that represents the asynchronous operation, containing the entity if found, otherwise null.</returns>
    public async Task<TEntity?> FindByIdAsync(int id)
    {
        return await appDbContext.Set<TEntity>().FindAsync(id);
    }

    /// <summary>
    ///     Updates an existing entity in the repository.
    /// </summary>
    /// <param name="entity">The entity to update.</param>
    public void Update(TEntity entity)
    {
        appDbContext.Set<TEntity>().Update(entity);
    }

    /// <summary>
    ///     Removes an entity from the repository.
    /// </summary>
    /// <param name="entity">The entity to remove.</param>
    public void Remove(TEntity entity)
    {
        appDbContext.Set<TEntity>().Remove(entity);
    }

    /// <summary>
    ///     Asynchronously retrieves all entities from the repository.
    /// </summary>
    /// <returns>A task that represents the asynchronous operation, containing an enumerable of all entities.</returns>
    public async Task<IEnumerable<TEntity>> ListAsync()
    {
        return await appDbContext.Set<TEntity>().ToListAsync();
    }
}