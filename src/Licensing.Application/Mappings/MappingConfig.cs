namespace Licensing.Application.Mappings;

using Ardalis.GuardClauses;
using Contracts.Events;
using Domain.Entities;
using Mapster;

/// <summary>
/// Конфигурация маппинга для Mapster.
/// </summary>
public static class MappingConfig
{
    /// <summary>
    /// Настраивает маппинг для всех сущностей и DTOs.
    /// </summary>
    /// <param name="config">Конфигурация TypeAdapterConfig.</param>
    public static void ConfigureMappings(TypeAdapterConfig config)
    {
        Guard.Against.Null(config);
        ConfigureIntegrationEventMappings(config);
    }

    private static void ConfigureIntegrationEventMappings(TypeAdapterConfig config)
    {
        // TenantLicense -> LicenseCreatedIntegrationEvent
        config.NewConfig<TenantLicense, LicenseCreatedIntegrationEvent>()
            .Map(dest => dest.licenseId, src => src.Id)
            .Map(dest => dest.tenantId, src => src.TenantId.Value)
            .Map(dest => dest.planId, src => src.PlanId != null ? src.PlanId.Value : (Guid?)null)
            .Map(dest => dest.status, src => src.Status.Name)
            .Map(dest => dest.createdAt, src => DateTime.UtcNow);

        // TenantLicense -> LicenseActivatedIntegrationEvent
        config.NewConfig<TenantLicense, LicenseActivatedIntegrationEvent>()
            .Map(dest => dest.licenseId, src => src.Id)
            .Map(dest => dest.tenantId, src => src.TenantId.Value)
            .Map(dest => dest.planId, src => src.PlanId!.Value)
            .Map(dest => dest.activatedAt, src => DateTime.UtcNow);

        // TenantLicense -> LicenseSuspendedIntegrationEvent
        config.NewConfig<TenantLicense, LicenseSuspendedIntegrationEvent>()
            .Map(dest => dest.licenseId, src => src.Id)
            .Map(dest => dest.tenantId, src => src.TenantId.Value)
            .Map(dest => dest.planId, src => src.PlanId != null ? src.PlanId.Value : (Guid?)null)
            .Map(dest => dest.suspendedAt, src => DateTime.UtcNow);
    }
}
