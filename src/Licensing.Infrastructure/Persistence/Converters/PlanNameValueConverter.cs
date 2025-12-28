namespace Licensing.Infrastructure.Persistence.Converters;

using Licensing.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

/// <summary>
/// Конвертер для преобразования PlanName Value Object в string для хранения в БД.
/// </summary>
public sealed class PlanNameValueConverter : ValueConverter<PlanName, string>
{
    /// <summary>
    /// Инициализирует новый экземпляр класса <see cref="PlanNameValueConverter"/>.
    /// </summary>
    public PlanNameValueConverter()
        : base(
            v => v.Value,
            v => PlanName.FromString(v))
    {
    }
}
