namespace Licensing.Api.Endpoints.Plans.Requests;

/// <summary>
/// Запрос на создание тарифного плана.
/// </summary>
internal sealed class CreatePlanRequest
{
    /// <summary>
    /// Название плана.
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Описание плана.
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// Признак активности плана.
    /// </summary>
    public bool IsActive { get; set; } = true;
}
