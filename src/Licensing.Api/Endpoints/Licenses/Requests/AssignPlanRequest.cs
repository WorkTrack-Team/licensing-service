namespace Licensing.Api.Endpoints.Licenses.Requests;

/// <summary>
/// Запрос на назначение тарифного плана.
/// </summary>
internal sealed class AssignPlanRequest
{
    /// <summary>
    /// Идентификатор арендатора.
    /// </summary>
    public Guid TenantId { get; set; }

    /// <summary>
    /// Идентификатор плана.
    /// </summary>
    public Guid PlanId { get; set; }

    /// <summary>
    /// Дата истечения лицензии (опционально).
    /// </summary>
    public DateTimeOffset? ExpiresAt { get; set; }
}
