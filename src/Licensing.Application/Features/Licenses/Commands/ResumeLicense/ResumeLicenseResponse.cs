namespace Licensing.Application.Features.Licenses.Commands.ResumeLicense;

/// <summary>
/// Ответ на команду возобновления лицензии.
/// </summary>
public sealed record ResumeLicenseResponse(
    Guid licenseId,
    Guid tenantId,
    string status,
    DateTimeOffset resumedAt);
