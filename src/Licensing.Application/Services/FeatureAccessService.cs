namespace Licensing.Application.Services;

using Ardalis.GuardClauses;
using Licensing.Domain.Interfaces;
using Licensing.Domain.ValueObjects;
using Microsoft.Extensions.Logging;

/// <summary>
/// Реализация сервиса для проверки доступа к фичам лицензии.
/// </summary>
public sealed class FeatureAccessService(
    ITenantLicenseRepository licenseRepository,
    IPlanRepository planRepository,
    ILogger<FeatureAccessService> logger)
    : IFeatureAccessService
{
    /// <inheritdoc />
    public async Task<(bool HasAccess, string? Reason)> CheckFeatureAccessAsync(
        TenantId tenantId,
        FeatureKey featureKey,
        CancellationToken cancellationToken = default)
    {
        Guard.Against.Default(tenantId);
        Guard.Against.Null(featureKey);

        try
        {
            var license = await licenseRepository.GetByTenantIdAsync(tenantId, cancellationToken);

            if (license is null)
            {
                logger.LogWarning("License not found for tenant {TenantId}", tenantId.Value);
                return (false, "License not found");
            }

            // Проверяем, активна ли лицензия
            if (!license.IsActive())
            {
                logger.LogWarning(
                    "License is not active for tenant {TenantId}, status: {Status}",
                    tenantId.Value,
                    license.Status.Name);
                return (false, $"License is {license.Status.Name}");
            }

            // Если план не назначен, доступ запрещен
            if (license.PlanId is null)
            {
                logger.LogWarning("Plan not assigned for tenant {TenantId}", tenantId.Value);
                return (false, "Plan not assigned");
            }

            // Получаем план и проверяем наличие фичи
            var plan = await planRepository.GetByIdAsync(license.PlanId.Value, cancellationToken);

            if (plan is null)
            {
                logger.LogWarning("Plan {PlanId} not found for tenant {TenantId}", license.PlanId.Value, tenantId.Value);
                return (false, "Plan not found");
            }

            var feature = plan.GetFeature(featureKey);

            if (feature is null)
            {
                logger.LogWarning(
                    "Feature {FeatureKey} not found in plan {PlanId} for tenant {TenantId}",
                    featureKey.Value,
                    plan.Id,
                    tenantId.Value);
                return (false, $"Feature '{featureKey.Value}' not available in current plan");
            }

            // Фича найдена в плане - доступ разрешен
            logger.LogDebug(
                "Feature {FeatureKey} access granted for tenant {TenantId}, plan {PlanId}",
                featureKey.Value,
                tenantId.Value,
                plan.Id);
            return (true, null);
        }
#pragma warning disable CA1031 // Do not catch general exception types
        catch (Exception ex)
#pragma warning restore CA1031
        {
            logger.LogError(ex, "Error checking feature access for tenant {TenantId}, feature {FeatureKey}", tenantId.Value, featureKey.Value);
            return (false, "Internal error");
        }
    }

    /// <inheritdoc />
    public async Task<(bool HasAccess, string? Reason)> CheckAllFeaturesAccessAsync(
        TenantId tenantId,
        IReadOnlyList<FeatureKey> featureKeys,
        CancellationToken cancellationToken = default)
    {
        Guard.Against.Default(tenantId);
        Guard.Against.Null(featureKeys);
        Guard.Against.Zero(featureKeys.Count);

        foreach (var featureKey in featureKeys)
        {
            var (hasAccess, reason) = await CheckFeatureAccessAsync(tenantId, featureKey, cancellationToken);
            if (!hasAccess)
            {
                return (false, reason ?? "Access denied");
            }
        }

        return (true, null);
    }
}
