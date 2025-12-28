using Ardalis.Result;

namespace Licensing.Application.Features.Licenses.Commands.AssignPlan;

/// <summary>
/// Команда для назначения тарифного плана арендатору.
/// </summary>
public sealed record AssignPlanCommand(
    Guid tenantId,
    Guid planId,
    DateTimeOffset? expiresAt = null) : IRequest<Result<AssignPlanResponse>>;
