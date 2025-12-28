namespace Licensing.Api.Endpoints.Licenses.Responses;

/// <summary>
/// Ответ на назначение тарифного плана.
/// </summary>
internal sealed class AssignPlanResponse
{
    /// <summary>
    /// Идентификатор лицензии.
    /// </summary>
    public Guid LicenseId { get; set; }

    /// <summary>
    /// Идентификатор арендатора.
    /// </summary>
    public Guid TenantId { get; set; }

    /// <summary>
    /// Идентификатор плана.
    /// </summary>
    public Guid PlanId { get; set; }

    /// <summary>
    /// Дата истечения лицензии.
    /// </summary>
    public DateTimeOffset? ExpiresAt { get; set; }

    /// <summary>
    /// Дата обновления.
    /// </summary>
    public DateTimeOffset UpdatedAt { get; set; }
}
