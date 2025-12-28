namespace Licensing.Api.Endpoints.Licenses.Requests;

/// <summary>
/// Запрос для получения лицензии арендатора.
/// </summary>
internal sealed record GetLicenseRequest
{
    /// <summary>
    /// Получает или задает идентификатор арендатора.
    /// </summary>
    public Guid TenantId { get; init; }
}
