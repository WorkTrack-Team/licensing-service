using Ardalis.Result;
using Licensing.Contracts.Events;
using Licensing.Domain.Interfaces;
using Licensing.Domain.ValueObjects;
using Licensing.Infrastructure.Persistence;
using Mapster;
using Microsoft.Extensions.Logging;

namespace Licensing.Application.Features.Licenses.Commands.ResumeLicense;

/// <summary>
/// Обработчик команды возобновления лицензии.
/// </summary>
public sealed class ResumeLicenseCommandHandler(
    ITenantLicenseRepository repository,
    ApplicationDbContext dbContext,
    IIntegrationEventPublisher eventPublisher,
    IDateTimeProvider dateTimeProvider,
    IWorkTrackMetrics metrics,
    ILogger<ResumeLicenseCommandHandler> logger)
    : IRequestHandler<ResumeLicenseCommand, Result<ResumeLicenseResponse>>
{
    /// <inheritdoc />
    public async Task<Result<ResumeLicenseResponse>> Handle(
        ResumeLicenseCommand request,
        CancellationToken cancellationToken)
    {
        Guard.Against.Null(request);
        Guard.Against.Default(request.tenantId);

        using IDisposable timer = metrics.RecordDuration("license.resume.duration", new { operation = "resume" });

        try
        {
            var tenantId = TenantId.FromGuid(request.tenantId);
            var license = await repository.GetByTenantIdAsync(tenantId, cancellationToken);

            if (license is null)
            {
                metrics.IncrementCounter("license.resume", new { status = "not_found" });
                logger.LogWarning("Лицензия для арендатора {TenantId} не найдена", request.tenantId);
                return Result<ResumeLicenseResponse>.NotFound($"Лицензия для арендатора {request.tenantId} не найдена.");
            }

            license.Resume();
            await dbContext.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

            // Публикуем интеграционное событие активации
            if (license.PlanId is not null)
            {
                // Используем Mapster для маппинга из доменной сущности в интеграционное событие
                var activatedEvent = license.Adapt<LicenseActivatedIntegrationEvent>();
                await eventPublisher.PublishAsync(activatedEvent, cancellationToken);
            }

            metrics.IncrementCounter("license.resume", new { status = "success" });
            logger.LogInformation("Лицензия для арендатора {TenantId} успешно возобновлена", request.tenantId);

            return Result<ResumeLicenseResponse>.Success(new ResumeLicenseResponse(
                license.Id,
                license.TenantId.Value,
                license.Status.Name,
                dateTimeProvider.UtcNow));
        }
#pragma warning disable CA1031 // Do not catch general exception types
        catch (Exception ex)
#pragma warning restore CA1031
        {
            metrics.IncrementCounter("license.resume", new { status = "error" });
            metrics.RecordException(ex, new { operation = "resume", entity = "License" });
            logger.LogError(ex, "Ошибка при возобновлении лицензии для арендатора {TenantId}", request.tenantId);
            return Result<ResumeLicenseResponse>.Error("Внутренняя ошибка при обработке запроса");
        }
    }
}
