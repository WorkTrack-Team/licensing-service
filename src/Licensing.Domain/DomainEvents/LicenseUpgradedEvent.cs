namespace Licensing.Domain.DomainEvents;

/// <summary>
/// Событие обновления/апгрейда лицензии.
/// </summary>
public sealed class LicenseUpgradedEvent : DomainEventBase
{
    /// <summary>
    /// Инициализирует новый экземпляр класса <see cref="LicenseUpgradedEvent"/>.
    /// </summary>
    /// <param name="licenseId">Идентификатор лицензии.</param>
    /// <param name="tenantId">Идентификатор арендатора.</param>
    /// <param name="newPlanId">Идентификатор нового плана.</param>
    /// <param name="previousPlanId">Идентификатор предыдущего плана.</param>
    /// <param name="upgradedAt">Дата обновления.</param>
    public LicenseUpgradedEvent(
        Guid licenseId,
        Guid tenantId,
        Guid newPlanId,
        Guid previousPlanId,
        DateTimeOffset upgradedAt)
    {
        LicenseId = licenseId;
        TenantId = tenantId;
        NewPlanId = newPlanId;
        PreviousPlanId = previousPlanId;
        UpgradedAt = upgradedAt;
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
    /// Идентификатор нового плана.
    /// </summary>
    public Guid NewPlanId { get; }

    /// <summary>
    /// Идентификатор предыдущего плана.
    /// </summary>
    public Guid PreviousPlanId { get; }

    /// <summary>
    /// Дата обновления.
    /// </summary>
    public DateTimeOffset UpgradedAt { get; }
}
