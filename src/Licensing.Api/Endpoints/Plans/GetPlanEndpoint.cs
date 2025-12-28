namespace Licensing.Api.Endpoints.Plans;

using Ardalis.GuardClauses;
using FastEndpoints;
using Licensing.Application.Features.Plans.Queries.GetPlan;
using Licensing.Application.Features.Plans.Queries.GetPlan.Responses;
using MediatR;
using Requests;
using Responses;

/// <summary>
/// API endpoint для получения тарифного плана по ID.
/// </summary>
internal sealed class GetPlanEndpoint(ISender sender)
    : Endpoint<GetPlanRequest, PlanResponse>
{
    /// <inheritdoc />
    public override void Configure()
    {
        Get("/api/v1/plans/{planId}");
        AllowAnonymous(); // Note: Авторизация будет добавлена в будущем
        Summary(s =>
        {
            s.Summary = "Получает тарифный план по ID";
            s.Description = "Возвращает данные тарифного плана по указанному идентификатору";
            s.Responses[200] = "План найден";
            s.Responses[404] = "План не найден";
        });
    }

    /// <inheritdoc />
    public override async Task HandleAsync(GetPlanRequest request, CancellationToken ct)
    {
        Guard.Against.Null(request);

        var query = new GetPlanQuery(request.PlanId);

        PlanDto? result = await sender.Send(query, ct);

        if (result is null)
        {
            await Send.NotFoundAsync(ct);
            return;
        }

        PlanResponse response = new (
            result.Id,
            result.Name,
            result.Description,
            result.IsActive,
            result.CreatedAt,
            result.UpdatedAt,
            result.Features.Select(f => new FeatureResponse(
                f.Id,
                f.Key,
                f.Name,
                f.Description,
                f.Limit,
                f.IsUnlimited)).ToList());

        await Send.OkAsync(response, ct);
    }
}
