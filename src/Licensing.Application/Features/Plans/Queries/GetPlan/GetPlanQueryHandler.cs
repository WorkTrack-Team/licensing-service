namespace Licensing.Application.Features.Plans.Queries.GetPlan;

using Ardalis.GuardClauses;
using Licensing.Domain.Interfaces;
using MediatR;
using Microsoft.Extensions.Logging;
using Responses;
using WorkTrack.Monitoring.Metrics;

/// <summary>
/// Обработчик запроса для получения тарифного плана по ID.
/// </summary>
public sealed class GetPlanQueryHandler(
    IPlanRepository repository,
    IWorkTrackMetrics metrics,
    ILogger<GetPlanQueryHandler> logger)
    : IRequestHandler<GetPlanQuery, PlanDto?>
{
    /// <inheritdoc />
    public async Task<PlanDto?> Handle(GetPlanQuery request, CancellationToken cancellationToken)
    {
        Guard.Against.Null(request);
        Guard.Against.Default(request.planId);

        using IDisposable timer = metrics.RecordDuration("plan.get.duration", new { operation = "get" });

        try
        {
            var plan = await repository.GetByIdAsync(request.planId, cancellationToken);

            if (plan is null)
            {
                metrics.IncrementCounter("plan.get", new { status = "not_found" });
                logger.LogInformation("План {PlanId} не найден", request.planId);
                return null;
            }

            metrics.IncrementCounter("plan.get", new { status = "success" });
            logger.LogInformation("План {PlanId} успешно получен", request.planId);

            return new PlanDto(
                plan.Id,
                plan.Name.Value,
                plan.Description,
                plan.IsActive,
                plan.CreatedAt,
                plan.UpdatedAt,
                plan.Features.Select(f => new FeatureDto(
                    f.Id,
                    f.Key.Value,
                    f.Name,
                    f.Description,
                    f.Limit,
                    f.IsUnlimited)).ToList());
        }
#pragma warning disable S2139 // Either log this exception and handle it, or rethrow it with some contextual information
        catch (Exception ex)
#pragma warning restore S2139
        {
            metrics.IncrementCounter("plan.get", new { status = "error" });
            logger.LogError(ex, "Ошибка при получении плана {PlanId}", request.planId);
            throw;
        }
    }
}
