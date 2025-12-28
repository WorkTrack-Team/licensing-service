namespace Licensing.Infrastructure.Persistence;

using Ardalis.GuardClauses;
using Ardalis.SmartEnum.EFCore;
using Microsoft.EntityFrameworkCore;
using Licensing.Domain.Entities;
using WorkTrack.Data.Persistence;

/// <summary>
/// Контекст базы данных приложения.
/// </summary>
/// <param name="options">Параметры конфигурации контекста базы данных.</param>
public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
    : WorkTrackDbContext(options)
{
    /// <summary>
    /// Получает набор данных для тарифных планов.
    /// </summary>
    public DbSet<Plan> Plans => Set<Plan>();

    /// <summary>
    /// Получает набор данных для фич.
    /// </summary>
    public DbSet<Feature> Features => Set<Feature>();

    /// <summary>
    /// Получает набор данных для лицензий арендаторов.
    /// </summary>
    public DbSet<TenantLicense> TenantLicenses => Set<TenantLicense>();

    /// <summary>
    /// Настраивает модель данных.
    /// </summary>
    /// <param name="modelBuilder">Построитель модели.</param>
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        Guard.Against.Null(modelBuilder);

        base.OnModelCreating(modelBuilder);

        // Применение конфигураций из текущей сборки
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);
    }
}
