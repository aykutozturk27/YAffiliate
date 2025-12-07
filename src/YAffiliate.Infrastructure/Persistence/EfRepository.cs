using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using YAffiliate.Application.Abstractions.Persistence;
using YAffiliate.Domain.Concrete.Common;

namespace YAffiliate.Infrastructure.Persistence;

public class EfRepository<TEntity> : IRepository<TEntity> where TEntity : BaseEntity
{
    private readonly AppDbContext _context;

    public EfRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<TEntity?> GetByIdAsync(
        int id,
        Func<IQueryable<TEntity>, IQueryable<TEntity>>? include = null,
        CancellationToken ct = default)
    {
        IQueryable<TEntity> query = _context.Set<TEntity>();

        if (include != null)
            query = include(query);

        return await query.FirstOrDefaultAsync(x => x.Id == id, ct);
    }

    public async Task<TEntity?> FirstOrDefaultAsync(
        Expression<Func<TEntity, bool>> predicate,
        Func<IQueryable<TEntity>, IQueryable<TEntity>>? include = null,
        CancellationToken ct = default)
    {
        IQueryable<TEntity> query = _context.Set<TEntity>();

        if (include != null)
            query = include(query);

        return await query.FirstOrDefaultAsync(predicate, ct);
    }

    public async Task<List<TEntity>> GetListAsync(
        Expression<Func<TEntity, bool>>? predicate = null,
        Func<IQueryable<TEntity>, IQueryable<TEntity>>? include = null,
        CancellationToken ct = default)
    {
        IQueryable<TEntity> query = _context.Set<TEntity>();

        if (include != null)
            query = include(query);

        if (predicate != null)
            query = query.Where(predicate);

        return await query.ToListAsync(ct);
    }

    public async Task AddAsync(TEntity entity, CancellationToken ct = default)
        => await _context.Set<TEntity>().AddAsync(entity, ct);

    public async Task AddRangeAsync(IEnumerable<TEntity> entities, CancellationToken ct = default)
        => await _context.Set<TEntity>().AddRangeAsync(entities, ct);

    public void Update(TEntity entity)
        => _context.Set<TEntity>().Update(entity);

    public void Remove(TEntity entity)
        => _context.Set<TEntity>().Remove(entity);
}

