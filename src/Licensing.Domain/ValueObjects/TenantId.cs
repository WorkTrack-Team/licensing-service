using Ardalis.GuardClauses;

namespace Licensing.Domain.ValueObjects;

/// <summary>
/// Value Object для идентификатора арендатора.
/// </summary>
public sealed record TenantId
{
    /// <summary>
    /// Значение идентификатора.
    /// </summary>
    public Guid Value { get; }

    /// <summary>
    /// Инициализирует новый экземпляр <see cref="TenantId"/>.
    /// </summary>
    /// <param name="value">Значение идентификатора.</param>
    /// <exception cref="ArgumentException">Если значение равно Guid.Empty.</exception>
    private TenantId(Guid value)
    {
        Guard.Against.Default(value);
        Value = value;
    }

    /// <summary>
    /// Создает TenantId из Guid.
    /// </summary>
    /// <param name="value">Значение идентификатора.</param>
    /// <returns>Экземпляр TenantId.</returns>
    /// <exception cref="ArgumentException">Если значение равно Guid.Empty.</exception>
    public static TenantId FromGuid(Guid value)
    {
        Guard.Against.Default(value);
        return new TenantId(value);
    }

    /// <summary>
    /// Создает TenantId из строки.
    /// </summary>
    /// <param name="value">Строковое представление идентификатора.</param>
    /// <returns>Экземпляр TenantId.</returns>
    /// <exception cref="ArgumentException">Если строка не является валидным Guid или равна Guid.Empty.</exception>
    public static TenantId FromString(string value)
    {
        Guard.Against.NullOrWhiteSpace(value);

        if (!Guid.TryParse(value, out var guid))
        {
            throw new ArgumentException($"Некорректный формат TenantId: {value}. Ожидается валидный Guid.", nameof(value));
        }

        Guard.Against.Default(guid);
        return new TenantId(guid);
    }

    /// <summary>
    /// Преобразует TenantId в Guid.
    /// </summary>
    /// <returns>Значение идентификатора.</returns>
    public Guid ToGuid() => Value;

    /// <summary>
    /// Неявное преобразование в Guid.
    /// </summary>
    /// <param name="tenantId">Идентификатор арендатора.</param>
    public static implicit operator Guid(TenantId tenantId) => tenantId?.Value ?? Guid.Empty;

    /// <summary>
    /// Неявное преобразование из Guid.
    /// </summary>
    /// <param name="value">Значение идентификатора.</param>
    public static implicit operator TenantId(Guid value) => FromGuid(value);
}
