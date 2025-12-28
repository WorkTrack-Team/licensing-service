using Ardalis.GuardClauses;
using Licensing.Domain.ValueObjects;

namespace Licensing.Domain.Entities;

/// <summary>
/// Фича (функция) тарифного плана с лимитом.
/// </summary>
public sealed class Feature
{
    private Guid _planId;

    private Feature()
    {
        // EF Core
    }

    /// <summary>
    /// Создает новую фичу.
    /// </summary>
    /// <param name="id">Уникальный идентификатор фичи.</param>
    /// <param name="planId">Идентификатор тарифного плана.</param>
    /// <param name="key">Ключ фичи.</param>
    /// <param name="name">Название фичи.</param>
    /// <param name="description">Описание фичи.</param>
    /// <param name="limit">Лимит использования.</param>
    /// <param name="isUnlimited">Признак безлимитной фичи.</param>
    public Feature(
        Guid id,
        PlanId planId,
        FeatureKey key,
        string name,
        string? description,
        int? limit,
        bool isUnlimited)
    {
        Id = Guard.Against.Default(id);
        PlanId = Guard.Against.Default(planId);
        Key = Guard.Against.Null(key);
        Name = Guard.Against.NullOrWhiteSpace(name);
        Description = description;
        Limit = limit;
        IsUnlimited = isUnlimited;
    }

    /// <summary>
    /// Уникальный идентификатор фичи.
    /// </summary>
    public Guid Id { get; private set; }

    /// <summary>
    /// Идентификатор тарифного плана.
    /// </summary>
    public PlanId PlanId
    {
        get => Licensing.Domain.ValueObjects.PlanId.FromGuid(_planId);
        private set => _planId = value.Value;
    }

    /// <summary>
    /// Ключ фичи (например, "max_users", "max_projects").
    /// </summary>
    public FeatureKey Key { get; private set; } = null!;

    /// <summary>
    /// Название фичи.
    /// </summary>
    public string Name { get; private set; } = string.Empty;

    /// <summary>
    /// Описание фичи.
    /// </summary>
    public string? Description { get; private set; }

    /// <summary>
    /// Лимит использования (если не безлимитная).
    /// </summary>
    public int? Limit { get; private set; }

    /// <summary>
    /// Признак безлимитной фичи.
    /// </summary>
    public bool IsUnlimited { get; private set; }

    /// <summary>
    /// Обновляет информацию о фиче.
    /// </summary>
    /// <param name="name">Название фичи.</param>
    /// <param name="description">Описание фичи.</param>
    /// <param name="limit">Лимит использования.</param>
    /// <param name="isUnlimited">Признак безлимитного использования.</param>
    public void Update(string name, string? description, int? limit, bool isUnlimited)
    {
        Name = Guard.Against.NullOrWhiteSpace(name);
        Description = description;
        Limit = limit;
        IsUnlimited = isUnlimited;
    }

    /// <summary>
    /// Проверяет, доступна ли фича (для безлимитных) или есть ли еще квота (для лимитных).
    /// </summary>
    /// <param name="currentUsage">Текущее использование.</param>
    /// <returns>True, если фича доступна.</returns>
    public bool IsAvailable(int currentUsage)
    {
        if (IsUnlimited)
        {
            return true;
        }

        if (Limit is null)
        {
            return false;
        }

        return currentUsage < Limit.Value;
    }

    /// <summary>
    /// Возвращает оставшуюся квоту.
    /// </summary>
    /// <param name="currentUsage">Текущее использование.</param>
    /// <returns>Оставшаяся квота или null для безлимитных.</returns>
    public int? GetRemainingQuota(int currentUsage)
    {
        if (IsUnlimited)
        {
            return null;
        }

        if (Limit is null)
        {
            return 0;
        }

        var remaining = Limit.Value - currentUsage;
        return remaining > 0 ? remaining : 0;
    }
}
