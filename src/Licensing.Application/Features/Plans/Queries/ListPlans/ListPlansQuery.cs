namespace Licensing.Application.Features.Plans.Queries.ListPlans;

using Common.Models;
using MediatR;
using Responses;

/// <summary>
/// Запрос для получения списка тарифных планов с пагинацией.
/// </summary>
public sealed record ListPlansQuery(int pageNumber, int pageSize, bool? isActive = null)
    : IRequest<PagedResult<PlanSummaryDto>>
{
    /// <summary>
    /// Инициализирует новый экземпляр класса <see cref="ListPlansQuery"/>.
    /// </summary>
    public ListPlansQuery()
        : this(1, 10, null)
    {
    }

    /// <summary>
    /// Получает смещение для пагинации.
    /// </summary>
    public int Skip => (pageNumber - 1) * pageSize;

    /// <summary>
    /// Получает количество элементов для взятия.
    /// </summary>
    public int Take => pageSize;
}
