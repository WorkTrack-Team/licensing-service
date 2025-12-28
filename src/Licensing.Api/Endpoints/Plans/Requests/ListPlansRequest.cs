namespace Licensing.Api.Endpoints.Plans.Requests;

/// <summary>
/// Запрос для получения списка тарифных планов.
/// </summary>
internal sealed record ListPlansRequest
{
    /// <summary>
    /// Получает или задает номер страницы (начинается с 1).
    /// </summary>
    public int PageNumber { get; init; } = 1;

    /// <summary>
    /// Получает или задает размер страницы.
    /// </summary>
    public int PageSize { get; init; } = 10;

    /// <summary>
    /// Получает или задает фильтр по активности (null - все планы).
    /// </summary>
    public bool? IsActive { get; init; }
}
