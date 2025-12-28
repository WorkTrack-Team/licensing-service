namespace Licensing.Infrastructure.Installers;

using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Licensing.Domain.Interfaces;
using Licensing.Infrastructure.Metrics;
using Licensing.Infrastructure.Persistence;
using Licensing.Infrastructure.Persistence.Repositories;
using WorkTrack.Data.DependencyInjection;
using WorkTrack.Metrics.Database;
using WorkTrack.ServiceFoundation.Installers;

/// <summary>
/// Установщик сервисов для Infrastructure слоя.
/// Наследуется от ServiceInstallerBase для использования Template Method паттерна.
/// Автоматически регистрируется через AddWorkTrackFoundation.
/// </summary>
public class InfrastructureServiceInstaller : ServiceInstallerBase
{
    /// <summary>
    /// Устанавливает сервисы Infrastructure слоя.
    /// </summary>
    /// <param name="services">Коллекция сервисов.</param>
    /// <param name="configuration">Конфигурация приложения.</param>
    protected override void InstallServicesInternal(IServiceCollection services, IConfiguration configuration)
    {
        // Регистрация WorkTrack.Data с ApplicationDbContext
        // Настройки автоматически читаются из конфигурации (WorkTrack:Data) через ConfigureFromConfiguration()
        services.AddWorkTrackData<ApplicationDbContext>(
            configuration,
            options =>
            {
                // Переопределяем KeyPrefix из Licensing, если не указан в конфиге
                // ВАЖНО: Ключ конфигурации "WorkTrack:Licensing" должен оставаться "Licensing"
                // (не заменяться на имя сервиса), только значение должно быть именем сервиса
                if (string.IsNullOrWhiteSpace(options.CachedRepositoryOptions.KeyPrefix))
                {
                    // Пытаемся получить Licensing из конфигурации (ключ всегда "Licensing")
                    string? serviceName = configuration["WorkTrack:Licensing"];
                    options.CachedRepositoryOptions.KeyPrefix = serviceName ?? "Licensing";
                }
            },
            dbContextOptions =>
            {
                // Дополнительная настройка DbContext из конфигурации
                if (configuration.GetValue("WorkTrack:Data:EnableSensitiveDataLogging", false))
                {
                    dbContextOptions.EnableSensitiveDataLogging();
                }

                if (configuration.GetValue("WorkTrack:Data:EnableDetailedErrors", false))
                {
                    dbContextOptions.EnableDetailedErrors();
                }
            });

        // Регистрация репозиториев
        services.AddScoped<IPlanRepository, PlanRepository>();
        services.AddScoped<ITenantLicenseRepository, TenantLicenseRepository>();

        // Регистрация провайдера для метрик базы данных
        // Позволяет получать реальное количество активных подключений к БД
        services.AddScoped<IDatabaseConnectionProvider, EfCoreDatabaseConnectionProvider>();

        // Регистрация Health Checks
        const string databaseTag = "ready";
        services.AddHealthChecks()
            .AddCheck<HealthChecks.DatabaseHealthCheck>("database", tags: new[] { databaseTag });
    }
}
