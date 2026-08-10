using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using TourManagement.Domain.Entities;
using TourManagement.Domain.Interfaces.Repositories;
using TourManagement.Infrastructure.Data;
namespace TourManagement.Infrastructure.Repositories;
public class Repository<TEntity>(ApplicationDbContext dbContext, ILogger<Repository<TEntity>> logger) : IRepository<TEntity> where TEntity : BaseEntity
{
    protected readonly ApplicationDbContext DbContext = dbContext;
    protected readonly DbSet<TEntity> DbSet = dbContext.Set<TEntity>();
    public virtual async Task<IReadOnlyList<TEntity>> GetAllAsync(CancellationToken cancellationToken = default) => await DbSet.AsNoTracking().Where(x => x.IsActive).ToListAsync(cancellationToken);
    public virtual async Task<TEntity?> GetByIdAsync(int id, CancellationToken cancellationToken = default) => await DbSet.FirstOrDefaultAsync(x => x.Id == id && x.IsActive, cancellationToken);
    public virtual async Task<TEntity> AddAsync(TEntity entity, CancellationToken cancellationToken = default) { DbSet.Add(entity); await DbContext.SaveChangesAsync(cancellationToken); return entity; }
    public virtual async Task UpdateAsync(TEntity entity, CancellationToken cancellationToken = default) { DbSet.Update(entity); await DbContext.SaveChangesAsync(cancellationToken); }
    public virtual async Task DeleteAsync(int id, CancellationToken cancellationToken = default) { var entity = await GetByIdAsync(id, cancellationToken); if (entity is null) { logger.LogWarning("Entity {Entity} with id {Id} was not found for deletion", typeof(TEntity).Name, id); return; } entity.IsActive = false; entity.ModifiedDate = DateTime.UtcNow; await DbContext.SaveChangesAsync(cancellationToken); }
    public virtual Task<bool> ExistsAsync(int id, CancellationToken cancellationToken = default) => DbSet.AnyAsync(x => x.Id == id && x.IsActive, cancellationToken);
    public virtual async Task<IReadOnlyList<TEntity>> SearchAsync(string searchTerm, CancellationToken cancellationToken = default) => await GetAllAsync(cancellationToken);
}
