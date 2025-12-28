using Ardalis.GuardClauses;
using Licensing.Domain.Interfaces;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Licensing.Application.BackgroundServices;

/// <summary>
/// Фоновый сервис для проверки истечения лицензий.
/// </summary>
public sealed class LicenseExpirationCheckService : BackgroundService
{
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<LicenseExpirationCheckService> _logger;
    private readonly TimeSpan _checkInterval;

    /// <summary>
    /// Инициализирует новый экземпляр класса <see cref="LicenseExpirationCheckService"/>.
    /// </summary>
    /// <param name="serviceProvider">Провайдер сервисов.</param>
    /// <param name="logger">Логгер.</param>
    /// <param name="options">Опции сервиса.</param>
    public LicenseExpirationCheckService(
        IServiceProvider serviceProvider,
        ILogger<LicenseExpirationCheckService> logger,
        IOptions<LicenseExpirationCheckOptions> options)
    {
        Guard.Against.Null(serviceProvider);
        Guard.Against.Null(logger);
        Guard.Against.Null(options);
        _serviceProvider = serviceProvider;
        _logger = logger;
        _checkInterval = options.Value.CheckInterval;
    }

    /// <inheritdoc />
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("License Expiration Check Service started. Check interval: {Interval}", _checkInterval);

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await CheckExpiredLicensesAsync(stoppingToken).ConfigureAwait(false);
            }
#pragma warning disable CA1031 // Do not catch general exception types
            catch (Exception ex)
#pragma warning restore CA1031
            {
                _logger.LogError(ex, "Error occurred while checking expired licenses");
            }

            await Task.Delay(_checkInterval, stoppingToken).ConfigureAwait(false);
        }

        _logger.LogInformation("License Expiration Check Service stopped");
    }

    private async Task CheckExpiredLicensesAsync(CancellationToken cancellationToken)
    {
        using var scope = _serviceProvider.CreateScope();
        var licenseRepository = scope.ServiceProvider.GetRequiredService<ITenantLicenseRepository>();
        var dbContext = scope.ServiceProvider.GetRequiredService<Licensing.Infrastructure.Persistence.ApplicationDbContext>();

        // Получаем все активные лицензии (Active или Trial)
        var activeLicenses = await licenseRepository.GetActiveLicensesAsync(cancellationToken).ConfigureAwait(false);

        if (!activeLicenses.Any())
        {
            _logger.LogDebug("No active licenses to check");
            return;
        }

        _logger.LogDebug("Checking {Count} active licenses for expiration", activeLicenses.Count);

        int expiredCount = 0;
        foreach (var license in activeLicenses)
        {
            try
            {
                if (license.CheckExpiration())
                {
                    expiredCount++;
                    _logger.LogInformation(
                        "License {LicenseId} for tenant {TenantId} has expired",
                        license.Id,
                        license.TenantId.Value);
                }
            }
#pragma warning disable CA1031 // Do not catch general exception types
            catch (Exception ex)
#pragma warning restore CA1031
            {
                _logger.LogError(
                    ex,
                    "Error checking expiration for license {LicenseId}",
                    license.Id);
            }
        }

        if (expiredCount > 0)
        {
            await dbContext.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
            _logger.LogInformation("Expired {Count} licenses", expiredCount);
        }
    }
}

/// <summary>
/// Опции для сервиса проверки истечения лицензий.
/// </summary>
public sealed class LicenseExpirationCheckOptions
{
    /// <summary>
    /// Интервал проверки истечения лицензий.
    /// </summary>
    public TimeSpan CheckInterval { get; set; } = TimeSpan.FromHours(1);
}
