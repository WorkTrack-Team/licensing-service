namespace Licensing.Application.Installers;

using Licensing.Application.BackgroundServices;
using Licensing.Application.Services;
using Mapster;
using MapsterMapper;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

using Common.Behaviors;
using MediatR;
using WorkTrack.ServiceFoundation.Installers;

/// <summary>
/// Установщик сервисов для Application слоя.
/// </summary>
public sealed class ApplicationServiceInstaller : ServiceInstallerBase
{
    /// <summary>
    /// Устанавливает сервисы Application слоя.
    /// </summary>
    /// <param name="services">Коллекция сервисов.</param>
    /// <param name="configuration">Конфигурация приложения.</param>
    protected override void InstallServicesInternal(IServiceCollection services, IConfiguration configuration)
    {
        // Handlers и Validators регистрируются автоматически через MediatR и FluentValidation
        // в AddWorkTrackFoundation, если указать сборку Application в CommandHandlerAssemblies

        // Регистрация Mapster
        var typeAdapterConfig = new TypeAdapterConfig();
        Mappings.MappingConfig.ConfigureMappings(typeAdapterConfig);
        services.AddSingleton(typeAdapterConfig);
        services.AddScoped<IMapper>(sp => new Mapper(typeAdapterConfig));

        // Регистрация MediatR Pipeline Behaviors
        // Порядок важен: Metrics -> Handler
        services.AddScoped(typeof(IPipelineBehavior<,>), typeof(MetricsBehavior<,>));

        // Регистрация Application Services
        services.AddScoped<IFeatureAccessService, FeatureAccessService>();

        // Регистрация фоновых сервисов
        services.Configure<LicenseExpirationCheckOptions>(options =>
        {
            // Интервал проверки по умолчанию - 1 час
            // Можно переопределить через конфигурацию
            var intervalMinutes = configuration.GetValue<int>("WorkTrack:Licensing:ExpirationCheckIntervalMinutes", 60);
            options.CheckInterval = TimeSpan.FromMinutes(intervalMinutes);
        });
        services.AddHostedService<BackgroundServices.LicenseExpirationCheckService>();
    }
}
