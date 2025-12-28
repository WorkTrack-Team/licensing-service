namespace Licensing.Infrastructure.Persistence.Converters;

using Licensing.Domain.Enums;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

/// <summary>
/// Конвертер для преобразования LicenseStatus SmartEnum в int для хранения в БД.
/// </summary>
public sealed class LicenseStatusValueConverter : ValueConverter<LicenseStatus, int>
{
    /// <summary>
    /// Инициализирует новый экземпляр класса <see cref="LicenseStatusValueConverter"/>.
    /// </summary>
    public LicenseStatusValueConverter()
        : base(
            v => v.Value,
            v => LicenseStatus.FromValue(v))
    {
    }
}
