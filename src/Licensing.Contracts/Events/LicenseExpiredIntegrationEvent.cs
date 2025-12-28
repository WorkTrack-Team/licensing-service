namespace Licensing.Contracts.Events;

using WorkTrack.Events;
using WorkTrack.Events.Attributes;

/// <summary>
/// Интеграционное событие истечения лицензии.
/// </summary>
[IntegrationEvent("licensing.license.expired.v1", "Лицензия истекла")]
public sealed record LicenseExpiredIntegrationEvent(
    Guid licenseId,
    Guid tenantId,
    Guid? planId,
    DateTime expiredAt)
    : BaseIntegrationEvent;
