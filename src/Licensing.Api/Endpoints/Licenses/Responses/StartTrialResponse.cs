namespace Licensing.Api.Endpoints.Licenses.Responses;

/// <summary>
/// Ответ на запуск trial периода.
/// </summary>
internal sealed class StartTrialResponse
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
    /// Дата окончания trial периода.
    /// </summary>
    public DateTimeOffset TrialEndsAt { get; set; }

    /// <summary>
    /// Дата обновления.
    /// </summary>
    public DateTimeOffset UpdatedAt { get; set; }
}
