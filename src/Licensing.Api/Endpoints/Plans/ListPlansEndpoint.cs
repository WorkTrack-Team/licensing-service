namespace Licensing.Api.Endpoints.Plans;

using Ardalis.GuardClauses;
using FastEndpoints;
using Licensing.Application.Common.Models;
using Licensing.Application.Features.Plans.Queries.ListPlans;
using Licensing.Application.Features.Plans.Queries.ListPlans.Responses;
using MediatR;
using Requests;
using Responses;

/// <summary>
/// API endpoint для получения списка тарифных планов.
/// </summary>
internal sealed class ListPlansEndpoint(ISender sender)
    : Endpoint<ListPlansRequest, ListPlansResponse>
{
    /// <inheritdoc />
    public override void Configure()
    {
        Get("/api/v1/plans");
        AllowAnonymous(); // Note: Авторизация будет добавлена в будущем
        Summary(s =>
        {
            s.Summary = "Получает список тарифных планов";
            s.Description = "Возвращает список тарифных планов с пагинацией";
            s.Responses[200] = "Список планов успешно получен";
        });
    }

    /// <inheritdoc />
    public override async Task HandleAsync(ListPlansRequest request, CancellationToken ct)
    {
        Guard.Against.Null(request);

        var query = new ListPlansQuery(request.PageNumber, request.PageSize, request.IsActive);

        PagedResult<PlanSummaryDto> result = await sender.Send(query, ct);

        ListPlansResponse response = new (
            result.Items.Select(p => new PlanSummaryResponse(
                p.Id,
                p.Name,
                p.Description,
                p.IsActive,
                p.FeaturesCount,
                p.CreatedAt)).ToList(),
            result.TotalCount,
            result.PageNumber,
            result.PageSize,
            result.TotalPages,
            result.HasPreviousPage,
            result.HasNextPage);

        await Send.OkAsync(response, ct);
    }
}
