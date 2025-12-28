namespace Licensing.Api.Endpoints.Plans.Requests;

/// <summary>
/// Запрос для удаления тарифного плана.
/// </summary>
internal sealed record DeletePlanRequest
{
    /// <summary>
    /// Идентификатор тарифного плана.
    /// </summary>
    public Guid PlanId { get; init; }
}
