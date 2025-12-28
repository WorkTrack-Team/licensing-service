namespace Licensing.Domain.DomainEvents;

/// <summary>
/// Событие приостановки лицензии.
/// </summary>
public sealed class LicenseSuspendedEvent : DomainEventBase
{
    /// <summary>
    /// Инициализирует новый экземпляр класса <see cref="LicenseSuspendedEvent"/>.
    /// </summary>
    /// <param name="licenseId">Идентификатор лицензии.</param>
    /// <param name="tenantId">Идентификатор арендатора.</param>
    /// <param name="planId">Идентификатор плана.</param>
    /// <param name="suspendedAt">Дата приостановки.</param>
    public LicenseSuspendedEvent(
        Guid licenseId,
        Guid tenantId,
        Guid? planId,
        DateTimeOffset suspendedAt)
    {
        LicenseId = licenseId;
        TenantId = tenantId;
        PlanId = planId;
        SuspendedAt = suspendedAt;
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
    /// Дата приостановки.
    /// </summary>
    public DateTimeOffset SuspendedAt { get; }
}
