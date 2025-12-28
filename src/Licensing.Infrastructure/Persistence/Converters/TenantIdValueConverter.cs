namespace Licensing.Infrastructure.Persistence.Converters;

using Licensing.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

/// <summary>
/// Конвертер для преобразования TenantId Value Object в Guid для хранения в БД.
/// </summary>
public sealed class TenantIdValueConverter : ValueConverter<TenantId, Guid>
{
    /// <summary>
    /// Инициализирует новый экземпляр класса <see cref="TenantIdValueConverter"/>.
    /// </summary>
    public TenantIdValueConverter()
        : base(
            v => v.Value,
            v => TenantId.FromGuid(v))
    {
    }
}
