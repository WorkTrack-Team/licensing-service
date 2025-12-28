namespace Licensing.Api.Services;

using Ardalis.GuardClauses;
using Grpc.Core;
using Licensing.Application.Services;
using Licensing.Contracts.Protos;
using Licensing.Domain.Interfaces;
using Licensing.Domain.ValueObjects;
using Microsoft.Extensions.Logging;

/// <summary>
/// gRPC сервис для проверки доступа к фичам лицензии.
/// </summary>
internal sealed class LicensingGrpcService(
    IFeatureAccessService featureAccessService,
    ITenantLicenseRepository licenseRepository,
    ILogger<LicensingGrpcService> logger)
    : LicensingFacade.LicensingFacadeBase
{
    /// <inheritdoc />
    public override async Task<CheckFeatureAccessResponse> CheckFeatureAccess(
        CheckFeatureAccessRequest request,
        ServerCallContext context)
    {
        Guard.Against.Null(request);
        Guard.Against.Null(context);
        Guard.Against.NullOrWhiteSpace(request.TenantId);
        Guard.Against.NullOrWhiteSpace(request.FeatureKey);

        if (!Guid.TryParse(request.TenantId, out Guid tenantId))
        {
            throw new RpcException(new Status(StatusCode.InvalidArgument, "Invalid tenant_id format"));
        }

        try
        {
            var tenantIdVo = TenantId.FromGuid(tenantId);
            var featureKey = FeatureKey.FromString(request.FeatureKey);

            var (hasAccess, reason) = await featureAccessService.CheckFeatureAccessAsync(
                tenantIdVo,
                featureKey,
                context.CancellationToken);

            logger.LogDebug(
                "gRPC CheckFeatureAccess: Tenant {TenantId}, Feature {FeatureKey}, Result {Result}",
                tenantId,
                request.FeatureKey,
                hasAccess);

            return new CheckFeatureAccessResponse
            {
                HasAccess = hasAccess,
                Reason = reason ?? string.Empty,
            };
        }
        catch (ArgumentException ex)
        {
            logger.LogWarning(ex, "Invalid argument in gRPC CheckFeatureAccess: Tenant {TenantId}, Feature {FeatureKey}", request.TenantId, request.FeatureKey);
            throw new RpcException(new Status(StatusCode.InvalidArgument, ex.Message));
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error in gRPC CheckFeatureAccess");
            throw new RpcException(new Status(StatusCode.Internal, "Internal server error"));
        }
    }

    /// <inheritdoc />
    public override async Task<CheckFeatureAccessResponse> CheckAllFeaturesAccess(
        CheckAllFeaturesAccessRequest request,
        ServerCallContext context)
    {
        Guard.Against.Null(request);
        Guard.Against.Null(context);
        Guard.Against.NullOrWhiteSpace(request.TenantId);
        Guard.Against.Null(request.FeatureKeys);

        if (!Guid.TryParse(request.TenantId, out Guid tenantId))
        {
            throw new RpcException(new Status(StatusCode.InvalidArgument, "Invalid tenant_id format"));
        }

        if (request.FeatureKeys.Count == 0)
        {
            throw new RpcException(new Status(StatusCode.InvalidArgument, "At least one feature_key is required"));
        }

        try
        {
            var tenantIdVo = TenantId.FromGuid(tenantId);
            var featureKeys = request.FeatureKeys
                .Select(FeatureKey.FromString)
                .ToList();

            var (hasAccess, reason) = await featureAccessService.CheckAllFeaturesAccessAsync(
                tenantIdVo,
                featureKeys,
                context.CancellationToken);

            logger.LogDebug(
                "gRPC CheckAllFeaturesAccess: Tenant {TenantId}, Features {Count}, Result {Result}",
                tenantId,
                featureKeys.Count,
                hasAccess);

            return new CheckFeatureAccessResponse
            {
                HasAccess = hasAccess,
                Reason = reason ?? string.Empty,
            };
        }
        catch (ArgumentException ex)
        {
            logger.LogWarning(ex, "Invalid argument in gRPC CheckAllFeaturesAccess: Tenant {TenantId}", request.TenantId);
            throw new RpcException(new Status(StatusCode.InvalidArgument, ex.Message));
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error in gRPC CheckAllFeaturesAccess");
            throw new RpcException(new Status(StatusCode.Internal, "Internal server error"));
        }
    }

    /// <inheritdoc />
    public override async Task<GetLicenseInfoResponse> GetLicenseInfo(
        GetLicenseInfoRequest request,
        ServerCallContext context)
    {
        Guard.Against.Null(request);
        Guard.Against.Null(context);
        Guard.Against.NullOrWhiteSpace(request.TenantId);

        if (!Guid.TryParse(request.TenantId, out Guid tenantId))
        {
            throw new RpcException(new Status(StatusCode.InvalidArgument, "Invalid tenant_id format"));
        }

        try
        {
            var tenantIdVo = TenantId.FromGuid(tenantId);
            var license = await licenseRepository.GetByTenantIdAsync(tenantIdVo, context.CancellationToken);

            if (license is null)
            {
                throw new RpcException(new Status(StatusCode.NotFound, "License not found"));
            }

            logger.LogDebug(
                "gRPC GetLicenseInfo: Tenant {TenantId}, License {LicenseId}",
                tenantId,
                license.Id);

            var response = new GetLicenseInfoResponse
            {
                LicenseId = license.Id.ToString(),
                TenantId = license.TenantId.Value.ToString(),
                PlanId = license.PlanId?.Value.ToString() ?? string.Empty,
                Status = license.Status.Name,
                IsActive = license.IsActive(),
                TrialEndsAt = license.TrialEndsAt?.ToUnixTimeSeconds() ?? 0,
                ExpiresAt = license.ExpiresAt?.ToUnixTimeSeconds() ?? 0,
            };

            return response;
        }
        catch (RpcException)
        {
            throw;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error in gRPC GetLicenseInfo");
            throw new RpcException(new Status(StatusCode.Internal, "Internal server error"));
        }
    }
}
