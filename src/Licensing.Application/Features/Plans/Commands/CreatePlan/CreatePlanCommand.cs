using Ardalis.Result;

namespace Licensing.Application.Features.Plans.Commands.CreatePlan;

/// <summary>
/// Команда для создания нового тарифного плана.
/// </summary>
public sealed record CreatePlanCommand(
    string name,
    string? description,
    bool isActive) : IRequest<Result<CreatePlanResponse>>;
