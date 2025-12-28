namespace Licensing.Application.Features.Licenses.Commands.SuspendLicense;

/// <summary>
/// Ответ на команду приостановки лицензии.
/// </summary>
public sealed record SuspendLicenseResponse(
    Guid licenseId,
    Guid tenantId,
    string status,
    DateTimeOffset suspendedAt);
