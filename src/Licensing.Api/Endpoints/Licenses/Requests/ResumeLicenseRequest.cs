namespace Licensing.Api.Endpoints.Licenses.Requests;

/// <summary>
/// Запрос для возобновления лицензии арендатора.
/// </summary>
internal sealed record ResumeLicenseRequest
{
    /// <summary>
    /// Идентификатор арендатора.
    /// </summary>
    public Guid TenantId { get; init; }
}
