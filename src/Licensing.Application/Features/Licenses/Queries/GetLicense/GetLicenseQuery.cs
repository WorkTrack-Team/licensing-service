namespace Licensing.Application.Features.Licenses.Queries.GetLicense;

using MediatR;
using Responses;

/// <summary>
/// Запрос для получения лицензии арендатора.
/// </summary>
public sealed record GetLicenseQuery(Guid tenantId)
    : IRequest<LicenseDto?>;
