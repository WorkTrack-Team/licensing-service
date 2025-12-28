namespace Licensing.Domain.DomainEvents;

/// <summary>
/// Событие активации лицензии.
/// </summary>
public sealed class LicenseActivatedEvent : DomainEventBase
{
    /// <summary>
    /// Инициализирует новый экземпляр класса <see cref="LicenseActivatedEvent"/>.
    /// </summary>
    /// <param name="licenseId">Идентификатор лицензии.</param>
    /// <param name="tenantId">Идентификатор арендатора.</param>
    /// <param name="planId">Идентификатор плана.</param>
    /// <param name="activatedAt">Дата активации.</param>
    public LicenseActivatedEvent(
        Guid licenseId,
        Guid tenantId,
        Guid planId,
        DateTimeOffset activatedAt)
    {
        LicenseId = licenseId;
        TenantId = tenantId;
        PlanId = planId;
        ActivatedAt = activatedAt;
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
    public Guid PlanId { get; }

    /// <summary>
    /// Дата активации.
    /// </summary>
    public DateTimeOffset ActivatedAt { get; }
}
