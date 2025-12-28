using Ardalis.Result;
using Licensing.Domain.Interfaces;
using Licensing.Domain.ValueObjects;
using Licensing.Infrastructure.Persistence;
using Microsoft.Extensions.Logging;

namespace Licensing.Application.Features.Plans.Commands.UpdatePlan;

/// <summary>
/// Обработчик команды обновления плана.
/// </summary>
public sealed class UpdatePlanCommandHandler(
    IPlanRepository repository,
    ApplicationDbContext dbContext,
    IWorkTrackMetrics metrics,
    ILogger<UpdatePlanCommandHandler> logger)
    : IRequestHandler<UpdatePlanCommand, Result<UpdatePlanResponse>>
{
    /// <inheritdoc />
    public async Task<Result<UpdatePlanResponse>> Handle(
        UpdatePlanCommand request,
        CancellationToken cancellationToken)
    {
        Guard.Against.Null(request);
        Guard.Against.Default(request.planId);

        using IDisposable timer = metrics.RecordDuration("plan.update.duration", new { operation = "update" });

        try
        {
            var plan = await repository.GetByIdAsync(request.planId, cancellationToken);

            if (plan is null)
            {
                metrics.IncrementCounter("plan.update", new { status = "not_found" });
                logger.LogWarning("План с ID {PlanId} не найден", request.planId);
                return Result<UpdatePlanResponse>.NotFound($"План с ID {request.planId} не найден.");
            }

            // Обновляем поля, если они указаны
            if (!string.IsNullOrWhiteSpace(request.name))
            {
                plan.UpdateName(PlanName.FromString(request.name));
            }

            if (request.description is not null)
            {
                plan.UpdateDescription(request.description);
            }

            if (request.isActive.HasValue)
            {
                plan.SetActive(request.isActive.Value);
            }

            repository.Update(plan);
            await dbContext.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

            metrics.IncrementCounter("plan.update", new { status = "success" });
            logger.LogInformation("План {PlanId} успешно обновлен", request.planId);

            return Result<UpdatePlanResponse>.Success(new UpdatePlanResponse(
                plan.Id,
                plan.Name.Value,
                plan.IsActive,
                plan.UpdatedAt));
        }
#pragma warning disable CA1031 // Do not catch general exception types
        catch (Exception ex)
#pragma warning restore CA1031
        {
            metrics.IncrementCounter("plan.update", new { status = "error" });
            metrics.RecordException(ex, new { operation = "update", entity = "Plan" });
            logger.LogError(ex, "Ошибка при обновлении плана {PlanId}", request.planId);
            return Result<UpdatePlanResponse>.Error("Внутренняя ошибка при обработке запроса");
        }
    }
}
