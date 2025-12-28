using Ardalis.GuardClauses;
using Licensing.Domain.Entities;
using Licensing.Domain.Enums;
using Licensing.Domain.Interfaces;
using Licensing.Domain.ValueObjects;

namespace Licensing.Infrastructure.Persistence.Repositories;

/// <summary>
/// Репозиторий для работы с лицензиями арендаторов.
/// </summary>
/// <param name="dbContext">Контекст базы данных.</param>
public sealed class TenantLicenseRepository(ApplicationDbContext dbContext): ITenantLicenseRepository
{
    private readonly ApplicationDbContext _dbContext = Guard.Against.Null(dbContext);

    /// <inheritdoc />
    public async Task<TenantLicense?> GetByTenantIdAsync(TenantId tenantId, CancellationToken ct = default)
    {
        Guard.Against.Null(tenantId);

        // EF Core преобразует сравнение TenantId через TenantIdValueConverter в SQL
        return await _dbContext.TenantLicenses
            .FirstOrDefaultAsync(l => l.TenantId == tenantId, ct)
            .ConfigureAwait(false);
    }

    /// <inheritdoc />
    public async Task<TenantLicense?> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        return await _dbContext.TenantLicenses
            .FirstOrDefaultAsync(l => l.Id == id, ct)
            .ConfigureAwait(false);
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<TenantLicense>> GetActiveLicensesAsync(CancellationToken ct = default)
    {
        // Используем прямое сравнение SmartEnum - EF Core преобразует через SmartEnumValueConverter
        return await _dbContext.TenantLicenses
            .Where(l => l.Status == LicenseStatus.Active || l.Status == LicenseStatus.Trial)
            .ToListAsync(ct)
            .ConfigureAwait(false);
    }

    /// <inheritdoc />
    public void Add(TenantLicense license)
    {
        Guard.Against.Null(license);
        _dbContext.TenantLicenses.Add(license);
    }

    /// <inheritdoc />
    public void Update(TenantLicense license)
    {
        Guard.Against.Null(license);
        _dbContext.TenantLicenses.Update(license);
    }

    /// <inheritdoc />
    public async Task<bool> IsPlanUsedAsync(Guid planId, CancellationToken ct = default)
    {
        Guard.Against.Default(planId);

        // Проверяем, есть ли лицензии с указанным PlanId
        // PlanId может быть null в лицензиях, поэтому проверяем только не-null значения
        return await _dbContext.TenantLicenses
            .AnyAsync(l => l.PlanId != null && l.PlanId.Value == planId, ct)
            .ConfigureAwait(false);
    }
}
