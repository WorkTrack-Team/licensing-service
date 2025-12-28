using Ardalis.Result;

namespace Licensing.Application.Features.Plans.Commands.UpdatePlan;

/// <summary>
/// Команда для обновления тарифного плана.
/// </summary>
public sealed record UpdatePlanCommand(
    Guid planId,
    string? name,
    string? description,
    bool? isActive) : IRequest<Result<UpdatePlanResponse>>;
