namespace Licensing.Api.Endpoints.Plans.Responses;

/// <summary>
/// Ответ с данными тарифного плана.
/// </summary>
internal sealed record PlanResponse
{
    /// <summary>
    /// Инициализирует новый экземпляр класса <see cref="PlanResponse"/>.
    /// </summary>
    /// <param name="id">Идентификатор плана.</param>
    /// <param name="name">Название плана.</param>
    /// <param name="description">Описание плана.</param>
    /// <param name="isActive">Признак активности плана.</param>
    /// <param name="createdAt">Дата создания.</param>
    /// <param name="updatedAt">Дата обновления.</param>
    /// <param name="features">Список фич плана.</param>
    public PlanResponse(
        Guid id,
        string name,
        string? description,
        bool isActive,
        DateTimeOffset createdAt,
        DateTimeOffset updatedAt,
        IReadOnlyList<FeatureResponse> features)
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
    public IReadOnlyList<FeatureResponse> Features { get; }
}

/// <summary>
/// Ответ с данными фичи плана.
/// </summary>
internal sealed record FeatureResponse
{
    /// <summary>
    /// Инициализирует новый экземпляр класса <see cref="FeatureResponse"/>.
    /// </summary>
    /// <param name="id">Идентификатор фичи.</param>
    /// <param name="key">Ключ фичи.</param>
    /// <param name="name">Название фичи.</param>
    /// <param name="description">Описание фичи.</param>
    /// <param name="limit">Лимит использования.</param>
    /// <param name="isUnlimited">Признак безлимитной фичи.</param>
    public FeatureResponse(
        Guid id,
        string key,
        string name,
        string? description,
        int? limit,
        bool isUnlimited)
    {
        Id = id;
        Key = key;
        Name = name;
        Description = description;
        Limit = limit;
        IsUnlimited = isUnlimited;
    }

    /// <summary>
    /// Получает идентификатор фичи.
    /// </summary>
    public Guid Id { get; }

    /// <summary>
    /// Получает ключ фичи.
    /// </summary>
    public string Key { get; }

    /// <summary>
    /// Получает название фичи.
    /// </summary>
    public string Name { get; }

    /// <summary>
    /// Получает описание фичи.
    /// </summary>
    public string? Description { get; }

    /// <summary>
    /// Получает лимит использования.
    /// </summary>
    public int? Limit { get; }

    /// <summary>
    /// Получает признак безлимитной фичи.
    /// </summary>
    public bool IsUnlimited { get; }
}
