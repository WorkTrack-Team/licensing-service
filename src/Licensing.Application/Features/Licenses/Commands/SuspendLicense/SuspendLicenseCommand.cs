using Ardalis.Result;

namespace Licensing.Application.Features.Licenses.Commands.SuspendLicense;

/// <summary>
/// Команда для приостановки лицензии арендатора.
/// </summary>
public sealed record SuspendLicenseCommand(Guid tenantId) : IRequest<Result<SuspendLicenseResponse>>;
