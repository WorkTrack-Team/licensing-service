using Licensing.Api.Endpoints.Licenses.Requests;
using Licensing.Api.Endpoints.Licenses.Responses;
using Licensing.Application.Features.Licenses.Commands.ResumeLicense;

namespace Licensing.Api.Endpoints.Licenses;

/// <summary>
/// Endpoint для возобновления лицензии арендатора.
/// </summary>
internal sealed class ResumeLicenseEndpoint(ISender sender)
    : Endpoint<ResumeLicenseRequest, LicenseResponse>
{
    public override void Configure()
    {
        Post("/api/v1/tenants/{tenantId}/license/resume");
        AllowAnonymous(); // Note: Авторизация будет добавлена в будущем
        Summary(s =>
        {
            s.Summary = "Возобновить лицензию арендатора";
            s.Description = "Возобновляет приостановленную лицензию арендатора";
            s.Responses[200] = "Лицензия успешно возобновлена";
            s.Responses[404] = "Лицензия не найдена";
        });
    }

    public override async Task HandleAsync(ResumeLicenseRequest request, CancellationToken ct)
    {
        var command = new ResumeLicenseCommand(request.TenantId);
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

        var response = new LicenseResponse(
            result.Value!.licenseId,
            result.Value.tenantId,
            null,
            result.Value.status,
            null,
            null,
            DateTime.UtcNow,
            result.Value.resumedAt.DateTime);

        await Send.OkAsync(response, ct).ConfigureAwait(false);
    }
}
