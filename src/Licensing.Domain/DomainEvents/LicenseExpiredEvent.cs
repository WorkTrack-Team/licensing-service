namespace Licensing.Domain.DomainEvents;

/// <summary>
/// Событие истечения лицензии.
/// </summary>
public sealed class LicenseExpiredEvent : DomainEventBase
{
    /// <summary>
    /// Инициализирует новый экземпляр класса <see cref="LicenseExpiredEvent"/>.
    /// </summary>
    /// <param name="licenseId">Идентификатор лицензии.</param>
    /// <param name="tenantId">Идентификатор арендатора.</param>
    /// <param name="planId">Идентификатор плана.</param>
    /// <param name="expiredAt">Дата истечения.</param>
    public LicenseExpiredEvent(
        Guid licenseId,
        Guid tenantId,
        Guid? planId,
        DateTimeOffset expiredAt)
    {
        LicenseId = licenseId;
        TenantId = tenantId;
        PlanId = planId;
        ExpiredAt = expiredAt;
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
    /// Дата истечения.
    /// </summary>
    public DateTimeOffset ExpiredAt { get; }
}
