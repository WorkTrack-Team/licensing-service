namespace Licensing.Api.Endpoints.Plans.Requests;

/// <summary>
/// Запрос для обновления тарифного плана.
/// </summary>
internal sealed record UpdatePlanRequest
{
    /// <summary>
    /// Идентификатор тарифного плана.
    /// </summary>
    public Guid PlanId { get; init; }

    /// <summary>
    /// Новое название плана (опционально).
    /// </summary>
    public string? Name { get; init; }

    /// <summary>
    /// Новое описание плана (опционально).
    /// </summary>
    public string? Description { get; init; }

    /// <summary>
    /// Новый статус активности плана (опционально).
    /// </summary>
    public bool? IsActive { get; init; }
}
