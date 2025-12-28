using Ardalis.Result;
using Licensing.Api.Endpoints.Plans.Requests;
using Licensing.Api.Endpoints.Plans.Responses;
using Licensing.Application.Features.Plans.Commands.UpdatePlan;

namespace Licensing.Api.Endpoints.Plans;

/// <summary>
/// Endpoint для обновления тарифного плана.
/// </summary>
internal sealed class UpdatePlanEndpoint(ISender sender) : Endpoint<UpdatePlanRequest, PlanResponse>
{
    public override void Configure()
    {
        Put("/api/v1/plans/{planId}");
        AllowAnonymous(); // Note: Авторизация будет добавлена в будущем
        Summary(s =>
        {
            s.Summary = "Обновить тарифный план";
            s.Description = "Обновляет информацию о тарифном плане по его идентификатору";
            s.Responses[200] = "План успешно обновлен";
            s.Responses[404] = "План не найден";
            s.Responses[400] = "Некорректные данные запроса";
        });
    }

    public override async Task HandleAsync(UpdatePlanRequest request, CancellationToken ct)
    {
        var command = new UpdatePlanCommand(
            request.PlanId,
            request.Name,
            request.Description,
            request.IsActive);

        var result = await sender.Send(command, ct).ConfigureAwait(false);

        if (!result.IsSuccess)
        {
            if (result.Status == ResultStatus.NotFound)
            {
                await Send.NotFoundAsync(ct).ConfigureAwait(false);
            }
            else
            {
                HttpContext.Response.StatusCode = 400;
                await HttpContext.Response.WriteAsJsonAsync(
                    result.Errors,
                    ct).ConfigureAwait(false);
            }

            return;
        }

        var response = new PlanResponse(
            result.Value!.planId,
            result.Value.name,
            null,
            result.Value.isActive,
            DateTimeOffset.UtcNow,
            result.Value.updatedAt,
            new List<FeatureResponse>());

        await Send.OkAsync(response, ct).ConfigureAwait(false);
    }
}
