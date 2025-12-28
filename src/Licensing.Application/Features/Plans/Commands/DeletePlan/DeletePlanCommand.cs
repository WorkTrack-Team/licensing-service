namespace Licensing.Application.Features.Plans.Commands.DeletePlan;

/// <summary>
/// Команда для удаления тарифного плана.
/// </summary>
public sealed record DeletePlanCommand(Guid planId) : IRequest;
