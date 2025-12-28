using Licensing.Api.Endpoints.Licenses.Requests;
using Licensing.Application.Features.Licenses.Commands.StartTrial;

using ApiResponse = Licensing.Api.Endpoints.Licenses.Responses.StartTrialResponse;

namespace Licensing.Api.Endpoints.Licenses;

/// <summary>
/// Endpoint для запуска trial периода.
/// </summary>
internal sealed class StartTrialEndpoint(ISender sender)
    : Endpoint<StartTrialRequest, ApiResponse>
{
    public override void Configure()
    {
        Post("/api/v1/tenants/{TenantId}/trial/start");
        AllowAnonymous(); // Note: Авторизация будет добавлена в будущем
        Summary(s =>
        {
            s.Summary = "Запустить trial период для арендатора";
            s.Description = "Запускает trial период для указанного арендатора с указанным планом";
            s.Responses[200] = "Trial период успешно запущен";
            s.Responses[400] = "Некорректные данные запроса";
        });
    }

    public override async Task HandleAsync(StartTrialRequest request, CancellationToken ct)
    {
        var command = new StartTrialCommand(
            request.TenantId,
            request.PlanId,
            request.TrialDays);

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
            LicenseId = result.Value.licenseId,
            TenantId = result.Value.tenantId,
            PlanId = result.Value.planId,
            TrialEndsAt = result.Value.trialEndsAt,
            UpdatedAt = result.Value.updatedAt,
        };

        await Send.OkAsync(response, ct).ConfigureAwait(false);
    }
}
