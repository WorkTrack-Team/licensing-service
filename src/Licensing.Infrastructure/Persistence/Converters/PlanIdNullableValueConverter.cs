namespace Licensing.Infrastructure.Persistence.Converters;

using Licensing.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

/// <summary>
/// Конвертер для преобразования nullable PlanId Value Object в nullable Guid для хранения в БД.
/// </summary>
public sealed class PlanIdNullableValueConverter : ValueConverter<PlanId?, Guid?>
{
    /// <summary>
    /// Инициализирует новый экземпляр класса <see cref="PlanIdNullableValueConverter"/>.
    /// </summary>
    public PlanIdNullableValueConverter()
        : base(
            v => v != null ? v.Value : (Guid?)null,
            v => v.HasValue ? PlanId.FromGuid(v.Value) : null)
    {
    }
}
