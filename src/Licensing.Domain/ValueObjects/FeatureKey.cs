using Ardalis.GuardClauses;

namespace Licensing.Domain.ValueObjects;

/// <summary>
/// Value Object для ключа фичи (feature key).
/// Ключ должен соответствовать формату: буквы, цифры, дефисы и подчеркивания.
/// </summary>
public sealed record FeatureKey
{
    private const int MinLength = 1;
    private const int MaxLength = 100;

    /// <summary>
    /// Значение ключа фичи.
    /// </summary>
    public string Value { get; }

    /// <summary>
    /// Инициализирует новый экземпляр <see cref="FeatureKey"/>.
    /// </summary>
    /// <param name="value">Значение ключа фичи.</param>
    /// <exception cref="ArgumentException">Если значение не соответствует требованиям.</exception>
    private FeatureKey(string value)
    {
        Guard.Against.NullOrWhiteSpace(value);

        value = value.Trim();

        if (value.Length < MinLength)
        {
            throw new ArgumentException($"Ключ фичи не может быть короче {MinLength} символов.", nameof(value));
        }

        if (value.Length > MaxLength)
        {
            throw new ArgumentException($"Ключ фичи не может быть длиннее {MaxLength} символов.", nameof(value));
        }

        if (!IsValidKeyFormat(value))
        {
            throw new ArgumentException(
                $"Ключ фичи '{value}' имеет недопустимый формат. Разрешены только буквы, цифры, дефисы и подчеркивания.",
                nameof(value));
        }

        Value = value;
    }

    /// <summary>
    /// Проверяет, соответствует ли значение допустимому формату ключа.
    /// </summary>
    /// <param name="value">Проверяемое значение.</param>
    /// <returns>True, если формат допустим.</returns>
    private static bool IsValidKeyFormat(string value)
    {
        return !value.Any(ch => !char.IsLetterOrDigit(ch) && ch != '-' && ch != '_');
    }

    /// <summary>
    /// Создает FeatureKey из строки.
    /// </summary>
    /// <param name="value">Значение ключа фичи.</param>
    /// <returns>Экземпляр FeatureKey.</returns>
    /// <exception cref="ArgumentException">Если значение не соответствует требованиям.</exception>
    public static FeatureKey FromString(string value)
    {
        Guard.Against.NullOrWhiteSpace(value);
        return new FeatureKey(value);
    }

    /// <summary>
    /// Неявное преобразование в строку.
    /// </summary>
    /// <param name="featureKey">Ключ фичи.</param>
    public static implicit operator string(FeatureKey featureKey) => featureKey?.Value ?? string.Empty;

    /// <summary>
    /// Неявное преобразование из строки.
    /// </summary>
    /// <param name="value">Значение ключа фичи.</param>
    public static implicit operator FeatureKey(string value) => value == null ? null! : FromString(value);
}
