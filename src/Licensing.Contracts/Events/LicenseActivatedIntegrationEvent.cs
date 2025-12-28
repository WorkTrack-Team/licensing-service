namespace Licensing.Contracts.Events;

using WorkTrack.Events;
using WorkTrack.Events.Attributes;

/// <summary>
/// Интеграционное событие активации лицензии.
/// </summary>
[IntegrationEvent("licensing.license.activated.v1", "Лицензия активирована")]
public sealed record LicenseActivatedIntegrationEvent(
    Guid licenseId,
    Guid tenantId,
    Guid planId,
    DateTime activatedAt)
    : BaseIntegrationEvent;
