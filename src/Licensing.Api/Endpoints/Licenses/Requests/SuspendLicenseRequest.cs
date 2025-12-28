namespace Licensing.Api.Endpoints.Licenses.Requests;

/// <summary>
/// Запрос для приостановки лицензии арендатора.
/// </summary>
internal sealed record SuspendLicenseRequest
{
    /// <summary>
    /// Идентификатор арендатора.
    /// </summary>
    public Guid TenantId { get; init; }
}
