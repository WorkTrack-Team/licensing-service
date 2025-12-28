using Ardalis.Result;
using Licensing.Api.Endpoints.Licenses.Requests;
using Licensing.Api.Endpoints.Licenses.Responses;
using Licensing.Application.Features.Licenses.Commands.SuspendLicense;

namespace Licensing.Api.Endpoints.Licenses;

/// <summary>
/// Endpoint для приостановки лицензии арендатора.
/// </summary>
internal sealed class SuspendLicenseEndpoint(ISender sender) : Endpoint<SuspendLicenseRequest, LicenseResponse>
{
    public override void Configure()
    {
        Post("/api/v1/tenants/{tenantId}/license/suspend");
        AllowAnonymous(); // Note: Авторизация будет добавлена в будущем
        Summary(s =>
        {
            s.Summary = "Приостановить лицензию арендатора";
            s.Description = "Приостанавливает лицензию арендатора";
            s.Responses[200] = "Лицензия успешно приостановлена";
            s.Responses[404] = "Лицензия не найдена";
        });
    }

    public override async Task HandleAsync(SuspendLicenseRequest request, CancellationToken ct)
    {
        var command = new SuspendLicenseCommand(request.TenantId);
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

        var response = new LicenseResponse(
            result.Value!.licenseId,
            result.Value.tenantId,
            null,
            result.Value.status,
            null,
            null,
            DateTime.UtcNow,
            result.Value.suspendedAt.DateTime);

        await Send.OkAsync(response, ct).ConfigureAwait(false);
    }
}
