using Licensing.Api.Endpoints.Plans.Requests;
using Licensing.Application.Features.Plans.Commands.DeletePlan;

namespace Licensing.Api.Endpoints.Plans;

/// <summary>
/// Endpoint для удаления тарифного плана.
/// </summary>
internal sealed class DeletePlanEndpoint(ISender sender)
    : Endpoint<DeletePlanRequest>
{
    public override void Configure()
    {
        Delete("/api/v1/plans/{planId}");
        AllowAnonymous(); // Note: Авторизация будет добавлена в будущем
        Summary(s =>
        {
            s.Summary = "Удалить тарифный план";
            s.Description = "Удаляет тарифный план по его идентификатору";
            s.Responses[204] = "План успешно удален";
            s.Responses[404] = "План не найден";
            s.Responses[400] = "Некорректные данные запроса";
        });
    }

    public override async Task HandleAsync(DeletePlanRequest request, CancellationToken ct)
    {
        var command = new DeletePlanCommand(request.PlanId);

        try
        {
            await sender.Send(command, ct).ConfigureAwait(false);
            await Send.NoContentAsync(ct).ConfigureAwait(false);
        }
        catch (InvalidOperationException)
        {
            await Send.NotFoundAsync(ct).ConfigureAwait(false);
        }
    }
}
