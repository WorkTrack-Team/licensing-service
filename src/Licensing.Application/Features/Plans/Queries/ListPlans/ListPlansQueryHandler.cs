namespace Licensing.Application.Features.Plans.Queries.ListPlans;

using Ardalis.GuardClauses;
using Common.Models;
using Licensing.Domain.Interfaces;
using MediatR;
using Microsoft.Extensions.Logging;
using Responses;
using WorkTrack.Monitoring.Metrics;

/// <summary>
/// Обработчик запроса для получения списка тарифных планов.
/// </summary>
public sealed class ListPlansQueryHandler(
    IPlanRepository repository,
    IWorkTrackMetrics metrics,
    ILogger<ListPlansQueryHandler> logger)
    : IRequestHandler<ListPlansQuery, PagedResult<PlanSummaryDto>>
{
    /// <inheritdoc />
    public async Task<PagedResult<PlanSummaryDto>> Handle(ListPlansQuery request, CancellationToken cancellationToken)
    {
        Guard.Against.Null(request);

        using IDisposable timer = metrics.RecordDuration("plan.list.duration", new { operation = "list" });

        try
        {
            int totalCount = await repository.GetCountAsync(request.isActive, cancellationToken);
            var plans = await repository.GetPagedAsync(request.Skip, request.Take, request.isActive, cancellationToken);

            var planDtos = plans
                .Select(p => new PlanSummaryDto(
                    p.Id,
                    p.Name.Value,
                    p.Description,
                    p.IsActive,
                    p.Features.Count,
                    p.CreatedAt))
                .ToList();

            metrics.IncrementCounter("plan.list", new { status = "success" });
            logger.LogInformation("Получено {Count} планов из {Total}", planDtos.Count, totalCount);

            return new PagedResult<PlanSummaryDto>(
                planDtos,
                totalCount,
                request.pageNumber,
                request.pageSize);
        }
#pragma warning disable S2139 // Either log this exception and handle it, or rethrow it with some contextual information
        catch (Exception ex)
#pragma warning restore S2139
        {
            metrics.IncrementCounter("plan.list", new { status = "error" });
            logger.LogError(ex, "Ошибка при получении списка планов");
            throw;
        }
    }
}
