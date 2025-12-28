using Licensing.Api.Endpoints.Plans.Requests;
using Licensing.Application.Features.Plans.Commands.CreatePlan;

using ApiResponse = Licensing.Api.Endpoints.Plans.Responses.CreatePlanResponse;

namespace Licensing.Api.Endpoints.Plans;

/// <summary>
/// Endpoint для создания тарифного плана.
/// </summary>
internal sealed class CreatePlanEndpoint(ISender sender) : Endpoint<CreatePlanRequest, ApiResponse>
{
    public override void Configure()
    {
        Post("/api/v1/plans");
        AllowAnonymous(); // Note: Авторизация будет добавлена в будущем
        Summary(s =>
        {
            s.Summary = "Создать новый тарифный план";
            s.Description = "Создает новый тарифный план с указанными параметрами. " +
                           "После создания плана можно добавить функции (Features) через отдельные API.";
            s.Responses[200] = "План успешно создан";
            s.Responses[400] = "Некорректные данные запроса";
        });
    }

    public override async Task HandleAsync(CreatePlanRequest request, CancellationToken ct)
    {
        var command = new CreatePlanCommand(
            request.Name,
            request.Description,
            request.IsActive);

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

        var response = new ApiResponse
        {
            PlanId = result.Value.planId,
            Name = result.Value.name,
            IsActive = result.Value.isActive,
            CreatedAt = result.Value.createdAt,
        };

        await Send.OkAsync(response, ct).ConfigureAwait(false);
    }
}
