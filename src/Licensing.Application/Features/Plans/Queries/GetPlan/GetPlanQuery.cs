namespace Licensing.Application.Features.Plans.Queries.GetPlan;

using MediatR;
using Responses;

/// <summary>
/// Запрос для получения тарифного плана по ID.
/// </summary>
public sealed record GetPlanQuery(Guid planId)
    : IRequest<PlanDto?>;
