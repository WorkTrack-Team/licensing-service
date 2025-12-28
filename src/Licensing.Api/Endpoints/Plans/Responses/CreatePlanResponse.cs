namespace Licensing.Api.Endpoints.Plans.Responses;

/// <summary>
/// Ответ на создание тарифного плана.
/// </summary>
internal sealed class CreatePlanResponse
{
    /// <summary>
    /// Идентификатор созданного плана.
    /// </summary>
    public Guid PlanId { get; set; }

    /// <summary>
    /// Название плана.
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Признак активности плана.
    /// </summary>
    public bool IsActive { get; set; }

    /// <summary>
    /// Дата создания.
    /// </summary>
    public DateTimeOffset CreatedAt { get; set; }
}
