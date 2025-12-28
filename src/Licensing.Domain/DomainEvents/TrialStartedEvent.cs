namespace Licensing.Domain.DomainEvents;

/// <summary>
/// Событие запуска trial периода.
/// </summary>
public sealed class TrialStartedEvent : DomainEventBase
{
    /// <summary>
    /// Инициализирует новый экземпляр класса <see cref="TrialStartedEvent"/>.
    /// </summary>
    /// <param name="licenseId">Идентификатор лицензии.</param>
    /// <param name="tenantId">Идентификатор арендатора.</param>
    /// <param name="planId">Идентификатор плана.</param>
    /// <param name="trialEndsAt">Дата окончания trial периода.</param>
    public TrialStartedEvent(
        Guid licenseId,
        Guid tenantId,
        Guid planId,
        DateTimeOffset trialEndsAt)
    {
        LicenseId = licenseId;
        TenantId = tenantId;
        PlanId = planId;
        TrialEndsAt = trialEndsAt;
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
    /// Дата окончания trial периода.
    /// </summary>
    public DateTimeOffset TrialEndsAt { get; }
}
