using Ardalis.Result;
using Licensing.Contracts.Events;
using Licensing.Domain.Entities;
using Licensing.Domain.Exceptions;
using Licensing.Domain.ValueObjects;
using Licensing.Infrastructure.Persistence;
using Mapster;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Licensing.Application.Features.Licenses.Commands.AssignPlan;

/// <summary>
/// Обработчик команды назначения плана.
/// </summary>
public sealed class AssignPlanCommandHandler(
    ApplicationDbContext dbContext,
    ILogger<AssignPlanCommandHandler> logger,
    IIntegrationEventPublisher? eventPublisher = null)
    : IRequestHandler<AssignPlanCommand, Result<AssignPlanResponse>>
{
    private readonly ApplicationDbContext _dbContext = Guard.Against.Null(dbContext);
    private readonly ILogger<AssignPlanCommandHandler> _logger = Guard.Against.Null(logger);

    /// <inheritdoc />
    public async Task<Result<AssignPlanResponse>> Handle(
        AssignPlanCommand request,
        CancellationToken cancellationToken)
    {
        Guard.Against.Null(request);

        _logger.LogInformation(
            "Назначение плана {PlanId} арендатору {TenantId}",
            request.planId,
            request.tenantId);

        try
        {
            var license = await GetOrCreateLicenseAsync(request.tenantId, cancellationToken).ConfigureAwait(false);

            var planId = PlanId.FromGuid(request.planId);
            var previousStatus = license.Status;
            license.AssignPlan(planId, request.expiresAt);

            // Публикуем интеграционные события
            if (eventPublisher is not null)
            {
                try
                {
                    // Если лицензия была создана впервые, публикуем событие создания
                    if (previousStatus.Name == "Inactive")
                    {
                        // Используем Mapster для маппинга из доменной сущности в интеграционное событие
                        var createdEvent = license.Adapt<LicenseCreatedIntegrationEvent>();
                        await eventPublisher.PublishAsync(createdEvent, cancellationToken).ConfigureAwait(false);
                    }

                    // Публикуем событие активации лицензии
                    if (license.Status.Name == "Active")
                    {
                        // Используем Mapster для маппинга из доменной сущности в интеграционное событие
                        var activatedEvent = license.Adapt<LicenseActivatedIntegrationEvent>();
                        await eventPublisher.PublishAsync(activatedEvent, cancellationToken).ConfigureAwait(false);
                    }
                }
#pragma warning disable CA1031
                catch (Exception ex)
#pragma warning restore CA1031
                {
                    _logger.LogWarning(
                        ex,
                        "Failed to publish integration events for license {LicenseId}. License was updated successfully.",
                        license.Id);
                }
            }

            await _dbContext.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

            _logger.LogInformation("План {PlanId} успешно назначен арендатору {TenantId}", request.planId, request.tenantId);

            return Result<AssignPlanResponse>.Success(new AssignPlanResponse(
                license.Id,
                license.TenantId.Value,
                license.PlanId!.Value,
                license.ExpiresAt,
                license.UpdatedAt.HasValue ? new DateTimeOffset(license.UpdatedAt.Value) : DateTimeOffset.UtcNow));
        }
        catch (LicenseOperationException ex)
        {
            _logger.LogWarning(ex, "Невозможно назначить план для арендатора {TenantId}", request.tenantId);
            return Result<AssignPlanResponse>.Error(ex.Message);
        }
        catch (LicenseStateTransitionException ex)
        {
            _logger.LogWarning(ex, "Невозможно назначить план для арендатора {TenantId}", request.tenantId);
            return Result<AssignPlanResponse>.Error(ex.Message);
        }
        catch (DbUpdateException ex)
        {
            _logger.LogError(ex, "Ошибка базы данных при назначении плана для арендатора {TenantId}", request.tenantId);
            return Result<AssignPlanResponse>.Error("Ошибка при сохранении данных");
        }
#pragma warning disable S2139 // Either log this exception and handle it, or rethrow it with some contextual information
        catch (OperationCanceledException ex)
#pragma warning restore S2139
        {
            _logger.LogWarning(ex, "Операция назначения плана была отменена");
            throw;
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            _logger.LogError(ex, "Неожиданная ошибка при назначении плана");
            return Result<AssignPlanResponse>.Error("Внутренняя ошибка при обработке запроса");
        }
    }

    private async Task<TenantLicense> GetOrCreateLicenseAsync(Guid tenantId, CancellationToken cancellationToken)
    {
        var tenantIdVo = TenantId.FromGuid(tenantId);
        var license = await _dbContext.TenantLicenses
            .FirstOrDefaultAsync(l => l.TenantId.Value == tenantId, cancellationToken)
            .ConfigureAwait(false);

        if (license is null)
        {
            license = new TenantLicense(Guid.NewGuid(), tenantIdVo);
            _dbContext.TenantLicenses.Add(license);
        }

        return license;
    }
}
