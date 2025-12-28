namespace Licensing.Infrastructure.Persistence.Converters;

using Licensing.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

/// <summary>
/// Конвертер для преобразования FeatureKey Value Object в string для хранения в БД.
/// </summary>
public sealed class FeatureKeyValueConverter : ValueConverter<FeatureKey, string>
{
    /// <summary>
    /// Инициализирует новый экземпляр класса <see cref="FeatureKeyValueConverter"/>.
    /// </summary>
    public FeatureKeyValueConverter()
        : base(
            v => v.Value,
            v => FeatureKey.FromString(v))
    {
    }
}
