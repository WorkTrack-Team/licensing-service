namespace Licensing.Application.Features.Plans.Queries.GetPlan.Responses;

/// <summary>
/// DTO для тарифного плана.
/// </summary>
public sealed record PlanDto
{
    /// <summary>
    /// Инициализирует новый экземпляр класса <see cref="PlanDto"/>.
    /// </summary>
    /// <param name="id">Идентификатор плана.</param>
    /// <param name="name">Название плана.</param>
    /// <param name="description">Описание плана.</param>
    /// <param name="isActive">Признак активности плана.</param>
    /// <param name="createdAt">Дата создания.</param>
    /// <param name="updatedAt">Дата обновления.</param>
    /// <param name="features">Список фич плана.</param>
    public PlanDto(
        Guid id,
        string name,
        string? description,
        bool isActive,
        DateTimeOffset createdAt,
        DateTimeOffset updatedAt,
        IReadOnlyList<FeatureDto> features)
    {
        Id = id;
        Name = name;
        Description = description;
        IsActive = isActive;
        CreatedAt = createdAt;
        UpdatedAt = updatedAt;
        Features = features;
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
    /// Получает дату создания.
    /// </summary>
    public DateTimeOffset CreatedAt { get; }

    /// <summary>
    /// Получает дату обновления.
    /// </summary>
    public DateTimeOffset UpdatedAt { get; }

    /// <summary>
    /// Получает список фич плана.
    /// </summary>
    public IReadOnlyList<FeatureDto> Features { get; }
}
