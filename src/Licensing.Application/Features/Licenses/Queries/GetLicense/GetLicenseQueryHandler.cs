namespace Licensing.Application.Features.Licenses.Queries.GetLicense;

using Ardalis.GuardClauses;
using Licensing.Domain.Interfaces;
using Licensing.Domain.ValueObjects;
using MediatR;
using Microsoft.Extensions.Logging;
using Responses;
using WorkTrack.Monitoring.Metrics;

/// <summary>
/// Обработчик запроса для получения лицензии арендатора.
/// </summary>
public sealed class GetLicenseQueryHandler(
    ITenantLicenseRepository repository,
    IWorkTrackMetrics metrics,
    ILogger<GetLicenseQueryHandler> logger)
    : IRequestHandler<GetLicenseQuery, LicenseDto?>
{
    /// <inheritdoc />
    public async Task<LicenseDto?> Handle(GetLicenseQuery request, CancellationToken cancellationToken)
    {
        Guard.Against.Null(request);
        Guard.Against.Default(request.tenantId);

        using IDisposable timer = metrics.RecordDuration("license.get.duration", new { operation = "get" });

        try
        {
            var tenantId = TenantId.FromGuid(request.tenantId);
            var license = await repository.GetByTenantIdAsync(tenantId, cancellationToken);

            if (license is null)
            {
                metrics.IncrementCounter("license.get", new { status = "not_found" });
                logger.LogInformation("Лицензия для арендатора {TenantId} не найдена", request.tenantId);
                return null;
            }

            metrics.IncrementCounter("license.get", new { status = "success" });
            logger.LogInformation("Лицензия для арендатора {TenantId} успешно получена", request.tenantId);

            return new LicenseDto(
                license.Id,
                license.TenantId.Value,
                license.PlanId?.Value,
                license.Status.Name,
                license.TrialEndsAt,
                license.ExpiresAt,
                license.CreatedAt,
                license.UpdatedAt);
        }
#pragma warning disable S2139 // Either log this exception and handle it, or rethrow it with some contextual information
        catch (Exception ex)
#pragma warning restore S2139
        {
            metrics.IncrementCounter("license.get", new { status = "error" });
            logger.LogError(ex, "Ошибка при получении лицензии для арендатора {TenantId}", request.tenantId);
            throw;
        }
    }
}
