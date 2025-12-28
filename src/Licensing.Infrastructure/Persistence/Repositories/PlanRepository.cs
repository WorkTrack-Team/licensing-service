using Ardalis.GuardClauses;
using Licensing.Domain.Entities;
using Licensing.Domain.Interfaces;

namespace Licensing.Infrastructure.Persistence.Repositories;

/// <summary>
/// Репозиторий для работы с тарифными планами.
/// </summary>
/// <param name="dbContext">Контекст базы данных.</param>
public sealed class PlanRepository(ApplicationDbContext dbContext): IPlanRepository
{
    private readonly ApplicationDbContext _dbContext = Guard.Against.Null(dbContext);

    /// <inheritdoc />
    public async Task<Plan?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _dbContext.Plans
            .Include(p => p.Features)
            .FirstOrDefaultAsync(p => p.Id == id, cancellationToken)
            .ConfigureAwait(false);
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<Plan>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _dbContext.Plans
            .Include(p => p.Features)
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<Plan>> GetActivePlansAsync(CancellationToken cancellationToken = default)
    {
        return await _dbContext.Plans
            .Include(p => p.Features)
            .Where(p => p.IsActive)
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<Plan>> GetPagedAsync(int skip, int take, bool? isActive = null, CancellationToken cancellationToken = default)
    {
        var query = _dbContext.Plans
            .Include(p => p.Features)
            .AsQueryable();

        if (isActive.HasValue)
        {
            query = query.Where(p => p.IsActive == isActive.Value);
        }

        return await query
            .OrderBy(p => p.CreatedAt)
            .Skip(skip)
            .Take(take)
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);
    }

    /// <inheritdoc />
    public Task<int> GetCountAsync(bool? isActive = null, CancellationToken cancellationToken = default)
    {
        var query = _dbContext.Plans.AsQueryable();

        if (isActive.HasValue)
        {
            query = query.Where(p => p.IsActive == isActive.Value);
        }

        return query.CountAsync(cancellationToken);
    }

    /// <inheritdoc />
    public void Add(Plan plan)
    {
        Guard.Against.Null(plan);
        _dbContext.Plans.Add(plan);
    }

    /// <inheritdoc />
    public void Update(Plan plan)
    {
        Guard.Against.Null(plan);
        _dbContext.Plans.Update(plan);
    }

    /// <inheritdoc />
    public void Remove(Plan plan)
    {
        Guard.Against.Null(plan);
        _dbContext.Plans.Remove(plan);
    }
}
