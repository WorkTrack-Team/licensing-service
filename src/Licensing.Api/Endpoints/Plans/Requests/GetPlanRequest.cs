namespace Licensing.Api.Endpoints.Plans.Requests;

/// <summary>
/// Запрос для получения тарифного плана по ID.
/// </summary>
internal sealed record GetPlanRequest
{
    /// <summary>
    /// Получает или задает идентификатор плана.
    /// </summary>
    public Guid PlanId { get; init; }
}
