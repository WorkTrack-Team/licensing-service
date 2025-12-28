namespace Licensing.Application.Features.Plans.Queries.GetPlan.Responses;

/// <summary>
/// DTO для фичи плана.
/// </summary>
public sealed record FeatureDto
{
    /// <summary>
    /// Инициализирует новый экземпляр класса <see cref="FeatureDto"/>.
    /// </summary>
    /// <param name="id">Идентификатор фичи.</param>
    /// <param name="key">Ключ фичи.</param>
    /// <param name="name">Название фичи.</param>
    /// <param name="description">Описание фичи.</param>
    /// <param name="limit">Лимит использования.</param>
    /// <param name="isUnlimited">Признак безлимитной фичи.</param>
    public FeatureDto(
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
