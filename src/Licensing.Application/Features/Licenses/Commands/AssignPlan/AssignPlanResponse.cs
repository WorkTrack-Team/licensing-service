namespace Licensing.Application.Features.Licenses.Commands.AssignPlan;

/// <summary>
/// Ответ на команду назначения плана.
/// </summary>
public sealed record AssignPlanResponse(
    Guid licenseId,
    Guid tenantId,
    Guid planId,
    DateTimeOffset? expiresAt,
    DateTimeOffset updatedAt);
