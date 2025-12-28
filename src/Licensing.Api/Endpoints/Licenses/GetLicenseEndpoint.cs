namespace Licensing.Api.Endpoints.Licenses;

using Ardalis.GuardClauses;
using FastEndpoints;
using Licensing.Application.Features.Licenses.Queries.GetLicense;
using Licensing.Application.Features.Licenses.Queries.GetLicense.Responses;
using MediatR;
using Requests;
using Responses;

/// <summary>
/// API endpoint для получения лицензии арендатора.
/// </summary>
internal sealed class GetLicenseEndpoint(ISender sender)
    : Endpoint<GetLicenseRequest, LicenseResponse>
{
    /// <inheritdoc />
    public override void Configure()
    {
        Get("/api/v1/tenants/{tenantId}/license");
        AllowAnonymous(); // Note: Авторизация будет добавлена в будущем
        Summary(s =>
        {
            s.Summary = "Получает лицензию арендатора";
            s.Description = "Возвращает данные лицензии для указанного арендатора";
            s.Responses[200] = "Лицензия найдена";
            s.Responses[404] = "Лицензия не найдена";
        });
    }

    /// <inheritdoc />
    public override async Task HandleAsync(GetLicenseRequest request, CancellationToken ct)
    {
        Guard.Against.Null(request);

        var query = new GetLicenseQuery(request.TenantId);

        LicenseDto? result = await sender.Send(query, ct);

        if (result is null)
        {
            await Send.NotFoundAsync(ct);
            return;
        }

        LicenseResponse response = new (
            result.Id,
            result.TenantId,
            result.PlanId,
            result.Status,
            result.TrialEndsAt,
            result.ExpiresAt,
            result.CreatedAt,
            result.UpdatedAt);

        await Send.OkAsync(response, ct);
    }
}
