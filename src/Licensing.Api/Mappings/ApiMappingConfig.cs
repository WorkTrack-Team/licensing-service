namespace Licensing.Api.Mappings;

using Ardalis.GuardClauses;
using Licensing.Application.Features.Licenses.Commands.AssignPlan;
using Licensing.Api.Endpoints.Licenses.Responses;
using Mapster;

using ApplicationResponse = Licensing.Application.Features.Licenses.Commands.AssignPlan.AssignPlanResponse;

using ApiResponse = Licensing.Api.Endpoints.Licenses.Responses.AssignPlanResponse;

/// <summary>
/// Конфигурация маппинга для Mapster в API слое.
/// </summary>
internal static class ApiMappingConfig
{
    /// <summary>
    /// Настраивает маппинг для API слоя.
    /// </summary>
    /// <param name="config">Конфигурация TypeAdapterConfig.</param>
    public static void ConfigureMappings(TypeAdapterConfig config)
    {
        Guard.Against.Null(config);

        // Маппинг из Application Response в API Response
        config.NewConfig<ApplicationResponse, ApiResponse>()
            .Map(dest => dest.LicenseId, src => src.licenseId)
            .Map(dest => dest.TenantId, src => src.tenantId)
            .Map(dest => dest.PlanId, src => src.planId)
            .Map(dest => dest.ExpiresAt, src => src.expiresAt)
            .Map(dest => dest.UpdatedAt, src => src.updatedAt);
    }
}
