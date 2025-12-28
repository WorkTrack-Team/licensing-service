using Licensing.Domain.Interfaces;
using Licensing.Infrastructure.Persistence;
using Microsoft.Extensions.Logging;
using WorkTrack.Monitoring.Metrics;

namespace Licensing.Application.Features.Plans.Commands.DeletePlan;

/// <summary>
/// Обработчик команды удаления плана.
/// </summary>
public sealed class DeletePlanCommandHandler(
    IPlanRepository repository,
    ITenantLicenseRepository licenseRepository,
    ApplicationDbContext dbContext,
    IWorkTrackMetrics metrics,
    ILogger<DeletePlanCommandHandler> logger)
    : IRequestHandler<DeletePlanCommand>
{
    /// <inheritdoc />
    public async Task Handle(DeletePlanCommand request, CancellationToken cancellationToken)
    {
        Guard.Against.Null(request);
        Guard.Against.Default(request.planId);

        using IDisposable timer = metrics.RecordDuration("plan.delete.duration", new { operation = "delete" });

        try
        {
            var plan = await repository.GetByIdAsync(request.planId, cancellationToken);

            if (plan is null)
            {
                metrics.IncrementCounter("plan.delete", new { status = "not_found" });
                logger.LogWarning("План с ID {PlanId} не найден", request.planId);
                throw new InvalidOperationException($"План с ID {request.planId} не найден.");
            }

            // Проверяем, используется ли план в лицензиях
            bool isPlanUsed = await licenseRepository.IsPlanUsedAsync(request.planId, cancellationToken).ConfigureAwait(false);

            if (isPlanUsed)
            {
                metrics.IncrementCounter("plan.delete", new { status = "in_use" });
                logger.LogWarning("План с ID {PlanId} используется в лицензиях и не может быть удален", request.planId);
                throw new InvalidOperationException($"План с ID {request.planId} используется в лицензиях и не может быть удален.");
            }

            repository.Remove(plan);
            await dbContext.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

            metrics.IncrementCounter("plan.delete", new { status = "success" });
            logger.LogInformation("План {PlanId} успешно удален", request.planId);
        }
#pragma warning disable S2139 // Either log this exception and handle it, or rethrow it with some contextual information
        catch (Exception ex)
#pragma warning restore S2139
        {
            metrics.IncrementCounter("plan.delete", new { status = "error" });
            metrics.RecordException(ex, new { operation = "delete", entity = "Plan" });
            logger.LogError(ex, "Ошибка при удалении плана {PlanId}", request.planId);
            throw;
        }
    }
}
