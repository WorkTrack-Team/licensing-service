namespace Licensing.Infrastructure.HealthChecks;

using Microsoft.Extensions.Diagnostics.HealthChecks;
using Licensing.Infrastructure.Persistence;

/// <summary>
/// Проверяет доступность базы данных.
/// </summary>
/// <param name="dbContext">Контекст базы данных.</param>
public sealed class DatabaseHealthCheck(ApplicationDbContext dbContext)
    : IHealthCheck
{
    /// <inheritdoc />
    public async Task<HealthCheckResult> CheckHealthAsync(
        HealthCheckContext context,
        CancellationToken cancellationToken = default)
    {
        try
        {
            // Проверяем подключение к БД
            bool canConnect = await dbContext.Database.CanConnectAsync(cancellationToken);

            if (canConnect)
            {
                return HealthCheckResult.Healthy("Database is available.");
            }

            return HealthCheckResult.Unhealthy("Database is unavailable.");
        }
#pragma warning disable CA1031 // Do not catch general exception types
        catch (Exception ex)
        {
            // Логируем исключение и возвращаем unhealthy статус
            // Используем общий Exception, так как CanConnectAsync может выбросить различные типы исключений
            return HealthCheckResult.Unhealthy("Database health check failed.", ex);
        }
#pragma warning restore CA1031
    }
}
