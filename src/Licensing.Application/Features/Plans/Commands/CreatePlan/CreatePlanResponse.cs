namespace Licensing.Application.Features.Plans.Commands.CreatePlan;

/// <summary>
/// Ответ на команду создания плана.
/// </summary>
public sealed record CreatePlanResponse(
    Guid planId,
    string name,
    bool isActive,
    DateTimeOffset createdAt);
