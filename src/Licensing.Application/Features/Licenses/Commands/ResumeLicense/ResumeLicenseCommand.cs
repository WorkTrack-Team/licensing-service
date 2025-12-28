using Ardalis.Result;

namespace Licensing.Application.Features.Licenses.Commands.ResumeLicense;

/// <summary>
/// Команда для возобновления лицензии арендатора.
/// </summary>
public sealed record ResumeLicenseCommand(Guid tenantId) : IRequest<Result<ResumeLicenseResponse>>;
