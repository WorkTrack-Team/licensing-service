namespace Licensing.Application.Features.Licenses.Commands.StartTrial;

/// <summary>
/// Ответ на команду запуска trial периода.
/// </summary>
public sealed record StartTrialResponse(
    Guid licenseId,
    Guid tenantId,
    Guid planId,
    DateTimeOffset trialEndsAt,
    DateTimeOffset updatedAt);
