using Ardalis.GuardClauses;

namespace Licensing.Domain.ValueObjects;

/// <summary>
/// Value Object для названия тарифного плана.
/// </summary>
public sealed record PlanName
{
    private const int MinLength = 1;
    private const int MaxLength = 200;

    /// <summary>
    /// Название плана.
    /// </summary>
    public string Value { get; }

    /// <summary>
    /// Инициализирует новый экземпляр <see cref="PlanName"/>.
    /// </summary>
    /// <param name="value">Название плана.</param>
    /// <exception cref="ArgumentException">Если значение пустое, null, слишком короткое или длинное.</exception>
    private PlanName(string value)
    {
        Guard.Against.NullOrWhiteSpace(value);

        value = value.Trim();

        if (value.Length < MinLength)
        {
            throw new ArgumentException($"Название плана не может быть короче {MinLength} символов.", nameof(value));
        }

        if (value.Length > MaxLength)
        {
            throw new ArgumentException($"Название плана не может быть длиннее {MaxLength} символов.", nameof(value));
        }

        Value = value;
    }

    /// <summary>
    /// Создает PlanName из строки.
    /// </summary>
    /// <param name="value">Название плана.</param>
    /// <returns>Экземпляр PlanName.</returns>
    /// <exception cref="ArgumentException">Если значение не соответствует требованиям.</exception>
    public static PlanName FromString(string value)
    {
        Guard.Against.NullOrWhiteSpace(value);
        return new PlanName(value);
    }

    /// <summary>
    /// Неявное преобразование в строку.
    /// </summary>
    /// <param name="planName">Название плана.</param>
    public static implicit operator string(PlanName planName) => planName?.Value ?? string.Empty;

    /// <summary>
    /// Неявное преобразование из строки.
    /// </summary>
    /// <param name="value">Значение названия плана.</param>
    public static implicit operator PlanName(string value) => value == null ? null! : FromString(value);
}
