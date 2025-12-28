namespace Licensing.Contracts.Events;

using WorkTrack.Events;
using WorkTrack.Events.Attributes;

/// <summary>
/// Интеграционное событие приостановки лицензии.
/// </summary>
[IntegrationEvent("licensing.license.suspended.v1", "Лицензия приостановлена")]
public sealed record LicenseSuspendedIntegrationEvent(
    Guid licenseId,
    Guid tenantId,
    Guid? planId,
    DateTime suspendedAt)
    : BaseIntegrationEvent;
