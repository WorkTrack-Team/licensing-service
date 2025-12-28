namespace Licensing.Contracts.Events;

using WorkTrack.Events;
using WorkTrack.Events.Attributes;

/// <summary>
/// Интеграционное событие создания лицензии.
/// </summary>
[IntegrationEvent("licensing.license.created.v1", "Лицензия создана")]
public sealed record LicenseCreatedIntegrationEvent(
    Guid licenseId,
    Guid tenantId,
    Guid? planId,
    string status,
    DateTime createdAt)
    : BaseIntegrationEvent;
