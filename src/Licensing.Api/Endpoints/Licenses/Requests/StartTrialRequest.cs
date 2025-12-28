namespace Licensing.Api.Endpoints.Licenses.Requests;

/// <summary>
/// Запрос на запуск trial периода.
/// </summary>
internal sealed class StartTrialRequest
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
    /// Количество дней trial периода.
    /// </summary>
    public int TrialDays { get; set; } = 14;
}
