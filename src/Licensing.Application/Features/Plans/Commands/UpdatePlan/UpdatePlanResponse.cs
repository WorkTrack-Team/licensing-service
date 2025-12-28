namespace Licensing.Application.Features.Plans.Commands.UpdatePlan;

/// <summary>
/// Ответ на команду обновления плана.
/// </summary>
public sealed record UpdatePlanResponse(
    Guid planId,
    string name,
    bool isActive,
    DateTimeOffset updatedAt);
