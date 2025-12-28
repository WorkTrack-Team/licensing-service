using Ardalis.Result;
using Licensing.Contracts.Events;
using Licensing.Domain.Interfaces;
using Licensing.Domain.ValueObjects;
using Licensing.Infrastructure.Persistence;
using Mapster;
using Microsoft.Extensions.Logging;

namespace Licensing.Application.Features.Licenses.Commands.SuspendLicense;

/// <summary>
/// Обработчик команды приостановки лицензии.
/// </summary>
public sealed class SuspendLicenseCommandHandler(
    ITenantLicenseRepository repository,
    ApplicationDbContext dbContext,
    IIntegrationEventPublisher eventPublisher,
    IDateTimeProvider dateTimeProvider,
    IWorkTrackMetrics metrics,
    ILogger<SuspendLicenseCommandHandler> logger)
    : IRequestHandler<SuspendLicenseCommand, Result<SuspendLicenseResponse>>
{
    /// <inheritdoc />
    public async Task<Result<SuspendLicenseResponse>> Handle(
        SuspendLicenseCommand request,
        CancellationToken cancellationToken)
    {
        Guard.Against.Null(request);
        Guard.Against.Default(request.tenantId);

        using IDisposable timer = metrics.RecordDuration("license.suspend.duration", new { operation = "suspend" });

        try
        {
            var tenantId = TenantId.FromGuid(request.tenantId);
            var license = await repository.GetByTenantIdAsync(tenantId, cancellationToken);

            if (license is null)
            {
                metrics.IncrementCounter("license.suspend", new { status = "not_found" });
                logger.LogWarning("Лицензия для арендатора {TenantId} не найдена", request.tenantId);
                return Result<SuspendLicenseResponse>.NotFound($"Лицензия для арендатора {request.tenantId} не найдена.");
            }

            license.Suspend();
            await dbContext.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

            // Публикуем интеграционное событие
            // Используем Mapster для маппинга из доменной сущности в интеграционное событие
            var suspendedEvent = license.Adapt<LicenseSuspendedIntegrationEvent>();
            await eventPublisher.PublishAsync(suspendedEvent, cancellationToken);

            metrics.IncrementCounter("license.suspend", new { status = "success" });
            logger.LogInformation("Лицензия для арендатора {TenantId} успешно приостановлена", request.tenantId);

            return Result<SuspendLicenseResponse>.Success(new SuspendLicenseResponse(
                license.Id,
                license.TenantId.Value,
                license.Status.Name,
                dateTimeProvider.UtcNow));
        }
#pragma warning disable CA1031 // Do not catch general exception types
        catch (Exception ex)
#pragma warning restore CA1031
        {
            metrics.IncrementCounter("license.suspend", new { status = "error" });
            metrics.RecordException(ex, new { operation = "suspend", entity = "License" });
            logger.LogError(ex, "Ошибка при приостановке лицензии для арендатора {TenantId}", request.tenantId);
            return Result<SuspendLicenseResponse>.Error("Внутренняя ошибка при обработке запроса");
        }
    }
}
