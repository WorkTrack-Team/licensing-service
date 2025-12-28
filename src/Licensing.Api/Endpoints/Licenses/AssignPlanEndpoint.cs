using Licensing.Api.Endpoints.Licenses.Requests;
using Licensing.Application.Features.Licenses.Commands.AssignPlan;
using Mapster;

using ApiResponse = Licensing.Api.Endpoints.Licenses.Responses.AssignPlanResponse;

namespace Licensing.Api.Endpoints.Licenses;

/// <summary>
/// Endpoint для назначения тарифного плана арендатору.
/// </summary>
internal sealed class AssignPlanEndpoint(ISender sender) : Endpoint<AssignPlanRequest, ApiResponse>
{
    public override void Configure()
    {
        Post("/api/v1/tenants/{TenantId}/license");
        AllowAnonymous(); // Note: Авторизация будет добавлена в будущем
        Summary(s =>
        {
            s.Summary = "Назначить тарифный план арендатору";
            s.Description = "Назначает указанный тарифный план арендатору и активирует лицензию";
            s.Responses[200] = "План успешно назначен";
            s.Responses[400] = "Некорректные данные запроса";
        });
    }

    public override async Task HandleAsync(AssignPlanRequest request, CancellationToken ct)
    {
        var command = new AssignPlanCommand(
            request.TenantId,
            request.PlanId,
            request.ExpiresAt);

        var result = await sender.Send(command, ct).ConfigureAwait(false);

        if (!result.IsSuccess)
        {
            if (result.Status == Ardalis.Result.ResultStatus.NotFound)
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

        var response = result.Value.Adapt<ApiResponse>();

        await Send.OkAsync(response, ct).ConfigureAwait(false);
    }
}
