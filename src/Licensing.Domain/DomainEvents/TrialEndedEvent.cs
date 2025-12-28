namespace Licensing.Domain.DomainEvents;

/// <summary>
/// Событие окончания trial периода.
/// </summary>
public sealed class TrialEndedEvent : DomainEventBase
{
    /// <summary>
    /// Инициализирует новый экземпляр класса <see cref="TrialEndedEvent"/>.
    /// </summary>
    /// <param name="licenseId">Идентификатор лицензии.</param>
    /// <param name="tenantId">Идентификатор арендатора.</param>
    /// <param name="planId">Идентификатор плана.</param>
    /// <param name="endedAt">Дата окончания.</param>
    public TrialEndedEvent(
        Guid licenseId,
        Guid tenantId,
        Guid? planId,
        DateTimeOffset endedAt)
    {
        LicenseId = licenseId;
        TenantId = tenantId;
        PlanId = planId;
        EndedAt = endedAt;
    }

    /// <summary>
    /// Идентификатор лицензии.
    /// </summary>
    public Guid LicenseId { get; }

    /// <summary>
    /// Идентификатор арендатора.
    /// </summary>
    public Guid TenantId { get; }

    /// <summary>
    /// Идентификатор плана.
    /// </summary>
    public Guid? PlanId { get; }

    /// <summary>
    /// Дата окончания.
    /// </summary>
    public DateTimeOffset EndedAt { get; }
}
