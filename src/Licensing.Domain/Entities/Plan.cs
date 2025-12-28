using Ardalis.GuardClauses;
using Licensing.Domain.DomainEvents;
using Licensing.Domain.ValueObjects;

namespace Licensing.Domain.Entities;

/// <summary>
/// Тарифный план.
/// </summary>
public sealed class Plan : IHasDomainEvents
{
    private readonly List<Feature> features = new List<Feature>();
    private readonly List<IDomainEvent> _domainEvents = new List<IDomainEvent>();

    private Plan()
    {
        // EF Core
    }

    /// <summary>
    /// Создает новый тарифный план.
    /// </summary>
    /// <param name="id">Уникальный идентификатор плана.</param>
    /// <param name="name">Название плана.</param>
    /// <param name="description">Описание плана.</param>
    /// <param name="isActive">Признак активности плана.</param>
    public Plan(
        Guid id,
        PlanName name,
        string? description,
        bool isActive)
    {
        Id = Guard.Against.Default(id);
        Name = Guard.Against.Null(name);
        Description = description;
        IsActive = isActive;
        CreatedAt = DateTimeOffset.UtcNow;
        UpdatedAt = DateTimeOffset.UtcNow;

        AddDomainEvent(new PlanCreatedEvent(Id, Name.Value, CreatedAt));
    }

    /// <summary>
    /// Уникальный идентификатор плана.
    /// </summary>
    public Guid Id { get; private set; }

    /// <summary>
    /// Название плана.
    /// </summary>
    public PlanName Name { get; private set; } = null!;

    /// <summary>
    /// Описание плана.
    /// </summary>
    public string? Description { get; private set; }

    /// <summary>
    /// Признак активности плана.
    /// </summary>
    public bool IsActive { get; private set; }

    /// <summary>
    /// Дата создания.
    /// </summary>
    public DateTimeOffset CreatedAt { get; private set; }

    /// <summary>
    /// Дата последнего обновления.
    /// </summary>
    public DateTimeOffset UpdatedAt { get; private set; }

    /// <summary>
    /// Фичи плана.
    /// </summary>
    public IReadOnlyCollection<Feature> Features => features.AsReadOnly();

    /// <summary>
    /// Доменные события (явная реализация интерфейса).
    /// </summary>
    IReadOnlyCollection<IDomainEvent> IHasDomainEvents.DomainEvents => _domainEvents.AsReadOnly();

    /// <summary>
    /// Очищает доменные события (явная реализация интерфейса).
    /// </summary>
    void IHasDomainEvents.ClearDomainEvents() => _domainEvents.Clear();

    /// <summary>
    /// Обновляет информацию о плане.
    /// </summary>
    /// <param name="name">Название плана.</param>
    /// <param name="description">Описание плана.</param>
    /// <param name="isActive">Признак активности плана.</param>
    public void Update(PlanName name, string? description, bool isActive)
    {
        Name = Guard.Against.Null(name);
        Description = description;
        IsActive = isActive;
        UpdatedAt = DateTimeOffset.UtcNow;

        AddDomainEvent(new PlanUpdatedEvent(Id, Name.Value, UpdatedAt));
    }

    /// <summary>
    /// Обновляет название плана.
    /// </summary>
    /// <param name="name">Новое название плана.</param>
    public void UpdateName(PlanName name)
    {
        Name = Guard.Against.Null(name);
        UpdatedAt = DateTimeOffset.UtcNow;
        AddDomainEvent(new PlanUpdatedEvent(Id, Name.Value, UpdatedAt));
    }

    /// <summary>
    /// Обновляет описание плана.
    /// </summary>
    /// <param name="description">Новое описание плана.</param>
    public void UpdateDescription(string? description)
    {
        Description = description;
        UpdatedAt = DateTimeOffset.UtcNow;
        AddDomainEvent(new PlanUpdatedEvent(Id, Name.Value, UpdatedAt));
    }

    /// <summary>
    /// Устанавливает статус активности плана.
    /// </summary>
    /// <param name="isActive">Признак активности плана.</param>
    public void SetActive(bool isActive)
    {
        IsActive = isActive;
        UpdatedAt = DateTimeOffset.UtcNow;
        AddDomainEvent(new PlanUpdatedEvent(Id, Name.Value, UpdatedAt));
    }

    /// <summary>
    /// Добавляет фичу к плану.
    /// </summary>
    /// <param name="key">Ключ фичи.</param>
    /// <param name="name">Название фичи.</param>
    /// <param name="description">Описание фичи.</param>
    /// <param name="limit">Лимит использования.</param>
    /// <param name="isUnlimited">Признак безлимитного использования.</param>
    public void AddFeature(
        FeatureKey key,
        string name,
        string? description,
        int? limit,
        bool isUnlimited)
    {
        Guard.Against.Null(key);
        Guard.Against.NullOrWhiteSpace(name);

        if (features.Any(f => f.Key == key))
        {
            throw new InvalidOperationException($"Feature with key '{key.Value}' already exists in plan '{Name.Value}'.");
        }

        var feature = new Feature(
            Guid.NewGuid(),
            PlanId.FromGuid(Id),
            key,
            name,
            description,
            limit,
            isUnlimited);

        features.Add(feature);
        UpdatedAt = DateTimeOffset.UtcNow;
    }

    /// <summary>
    /// Обновляет фичу плана.
    /// </summary>
    /// <param name="key">Ключ фичи.</param>
    /// <param name="name">Название фичи.</param>
    /// <param name="description">Описание фичи.</param>
    /// <param name="limit">Лимит использования.</param>
    /// <param name="isUnlimited">Признак безлимитного использования.</param>
    public void UpdateFeature(
        FeatureKey key,
        string name,
        string? description,
        int? limit,
        bool isUnlimited)
    {
        Guard.Against.Null(key);

        var feature = features.FirstOrDefault(f => f.Key == key);
        if (feature is null)
        {
            throw new InvalidOperationException($"Feature with key '{key.Value}' not found in plan '{Name.Value}'.");
        }

        feature.Update(name, description, limit, isUnlimited);
        UpdatedAt = DateTimeOffset.UtcNow;
    }

    /// <summary>
    /// Удаляет фичу из плана.
    /// </summary>
    /// <param name="key">Ключ фичи.</param>
    public void RemoveFeature(FeatureKey key)
    {
        Guard.Against.Null(key);

        var feature = features.FirstOrDefault(f => f.Key == key);
        if (feature is null)
        {
            throw new InvalidOperationException($"Feature with key '{key.Value}' not found in plan '{Name.Value}'.");
        }

        features.Remove(feature);
        UpdatedAt = DateTimeOffset.UtcNow;
    }

    /// <summary>
    /// Получает фичу по ключу.
    /// </summary>
    /// <param name="key">Ключ фичи.</param>
    /// <returns>Фича или null, если не найдена.</returns>
    public Feature? GetFeature(FeatureKey key)
    {
        Guard.Against.Null(key);
        return features.FirstOrDefault(f => f.Key == key);
    }

    private void AddDomainEvent(IDomainEvent domainEvent) => _domainEvents.Add(domainEvent);
}
