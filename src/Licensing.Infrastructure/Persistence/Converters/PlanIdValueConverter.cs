namespace Licensing.Infrastructure.Persistence.Converters;

using Licensing.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

/// <summary>
/// Конвертер для преобразования PlanId Value Object в Guid для хранения в БД.
/// </summary>
public sealed class PlanIdValueConverter : ValueConverter<PlanId, Guid>
{
    /// <summary>
    /// Инициализирует новый экземпляр класса <see cref="PlanIdValueConverter"/>.
    /// </summary>
    public PlanIdValueConverter()
        : base(
            v => v.Value,
            v => PlanId.FromGuid(v))
    {
    }
}
