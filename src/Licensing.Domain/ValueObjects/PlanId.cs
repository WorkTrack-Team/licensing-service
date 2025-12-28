using Ardalis.GuardClauses;

namespace Licensing.Domain.ValueObjects;

/// <summary>
/// Value Object для идентификатора тарифного плана.
/// </summary>
public sealed record PlanId
{
    /// <summary>
    /// Значение идентификатора.
    /// </summary>
    public Guid Value { get; }

    /// <summary>
    /// Инициализирует новый экземпляр <see cref="PlanId"/>.
    /// </summary>
    /// <param name="value">Значение идентификатора.</param>
    /// <exception cref="ArgumentException">Если значение равно Guid.Empty.</exception>
    private PlanId(Guid value)
    {
        Guard.Against.Default(value);
        Value = value;
    }

    /// <summary>
    /// Создает PlanId из Guid.
    /// </summary>
    /// <param name="value">Значение идентификатора.</param>
    /// <returns>Экземпляр PlanId.</returns>
    /// <exception cref="ArgumentException">Если значение равно Guid.Empty.</exception>
    public static PlanId FromGuid(Guid value)
    {
        Guard.Against.Default(value);
        return new PlanId(value);
    }

    /// <summary>
    /// Создает PlanId из строки.
    /// </summary>
    /// <param name="value">Строковое представление идентификатора.</param>
    /// <returns>Экземпляр PlanId.</returns>
    /// <exception cref="ArgumentException">Если строка не является валидным Guid или равна Guid.Empty.</exception>
    public static PlanId FromString(string value)
    {
        Guard.Against.NullOrWhiteSpace(value);

        if (!Guid.TryParse(value, out var guid))
        {
            throw new ArgumentException($"Некорректный формат PlanId: {value}. Ожидается валидный Guid.", nameof(value));
        }

        Guard.Against.Default(guid);
        return new PlanId(guid);
    }

    /// <summary>
    /// Преобразует PlanId в Guid.
    /// </summary>
    /// <returns>Значение идентификатора.</returns>
    public Guid ToGuid() => Value;

    /// <summary>
    /// Неявное преобразование в Guid.
    /// </summary>
    /// <param name="planId">Идентификатор плана.</param>
    public static implicit operator Guid(PlanId planId) => planId?.Value ?? Guid.Empty;

    /// <summary>
    /// Неявное преобразование из Guid.
    /// </summary>
    /// <param name="value">Значение идентификатора.</param>
    public static implicit operator PlanId(Guid value) => FromGuid(value);
}
