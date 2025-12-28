namespace Licensing.Application.Features.Plans.Queries.ListPlans.Responses;

/// <summary>
/// DTO для краткой информации о тарифном плане.
/// </summary>
public sealed record PlanSummaryDto
{
    /// <summary>
    /// Инициализирует новый экземпляр класса <see cref="PlanSummaryDto"/>.
    /// </summary>
    /// <param name="id">Идентификатор плана.</param>
    /// <param name="name">Название плана.</param>
    /// <param name="description">Описание плана.</param>
    /// <param name="isActive">Признак активности плана.</param>
    /// <param name="featuresCount">Количество фич в плане.</param>
    /// <param name="createdAt">Дата создания.</param>
    public PlanSummaryDto(
        Guid id,
        string name,
        string? description,
        bool isActive,
        int featuresCount,
        DateTimeOffset createdAt)
    {
        Id = id;
        Name = name;
        Description = description;
        IsActive = isActive;
        FeaturesCount = featuresCount;
        CreatedAt = createdAt;
    }

    /// <summary>
    /// Получает идентификатор плана.
    /// </summary>
    public Guid Id { get; }

    /// <summary>
    /// Получает название плана.
    /// </summary>
    public string Name { get; }

    /// <summary>
    /// Получает описание плана.
    /// </summary>
    public string? Description { get; }

    /// <summary>
    /// Получает признак активности плана.
    /// </summary>
    public bool IsActive { get; }

    /// <summary>
    /// Получает количество фич в плане.
    /// </summary>
    public int FeaturesCount { get; }

    /// <summary>
    /// Получает дату создания.
    /// </summary>
    public DateTimeOffset CreatedAt { get; }
}
