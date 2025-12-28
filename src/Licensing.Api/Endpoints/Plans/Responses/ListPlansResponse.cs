namespace Licensing.Api.Endpoints.Plans.Responses;

/// <summary>
/// Ответ со списком тарифных планов.
/// </summary>
internal sealed record ListPlansResponse
{
    /// <summary>
    /// Инициализирует новый экземпляр класса <see cref="ListPlansResponse"/>.
    /// </summary>
    /// <param name="items">Список планов.</param>
    /// <param name="totalCount">Общее количество планов.</param>
    /// <param name="pageNumber">Номер текущей страницы.</param>
    /// <param name="pageSize">Размер страницы.</param>
    /// <param name="totalPages">Общее количество страниц.</param>
    /// <param name="hasPreviousPage">Признак наличия предыдущей страницы.</param>
    /// <param name="hasNextPage">Признак наличия следующей страницы.</param>
    public ListPlansResponse(
        IReadOnlyList<PlanSummaryResponse> items,
        int totalCount,
        int pageNumber,
        int pageSize,
        int totalPages,
        bool hasPreviousPage,
        bool hasNextPage)
    {
        Items = items;
        TotalCount = totalCount;
        PageNumber = pageNumber;
        PageSize = pageSize;
        TotalPages = totalPages;
        HasPreviousPage = hasPreviousPage;
        HasNextPage = hasNextPage;
    }

    /// <summary>
    /// Получает список планов.
    /// </summary>
    public IReadOnlyList<PlanSummaryResponse> Items { get; }

    /// <summary>
    /// Получает общее количество планов.
    /// </summary>
    public int TotalCount { get; }

    /// <summary>
    /// Получает номер текущей страницы.
    /// </summary>
    public int PageNumber { get; }

    /// <summary>
    /// Получает размер страницы.
    /// </summary>
    public int PageSize { get; }

    /// <summary>
    /// Получает общее количество страниц.
    /// </summary>
    public int TotalPages { get; }

    /// <summary>
    /// Получает значение, указывающее, есть ли предыдущая страница.
    /// </summary>
    public bool HasPreviousPage { get; }

    /// <summary>
    /// Получает значение, указывающее, есть ли следующая страница.
    /// </summary>
    public bool HasNextPage { get; }
}

/// <summary>
/// Ответ с краткой информацией о тарифном плане.
/// </summary>
internal sealed record PlanSummaryResponse
{
    /// <summary>
    /// Инициализирует новый экземпляр класса <see cref="PlanSummaryResponse"/>.
    /// </summary>
    /// <param name="id">Идентификатор плана.</param>
    /// <param name="name">Название плана.</param>
    /// <param name="description">Описание плана.</param>
    /// <param name="isActive">Признак активности плана.</param>
    /// <param name="featuresCount">Количество фич в плане.</param>
    /// <param name="createdAt">Дата создания.</param>
    public PlanSummaryResponse(
        Guid id,
        string name,
        string? description,
        bool isActive,
        int featuresCount,
        DateTimeOffset createdAt)
    {
        Id = id;
        Name = name;
        Description = description;
        IsActive = isActive;
        FeaturesCount = featuresCount;
        CreatedAt = createdAt;
    }

    /// <summary>
    /// Получает идентификатор плана.
    /// </summary>
    public Guid Id { get; }

    /// <summary>
    /// Получает название плана.
    /// </summary>
    public string Name { get; }

    /// <summary>
    /// Получает описание плана.
    /// </summary>
    public string? Description { get; }

    /// <summary>
    /// Получает признак активности плана.
    /// </summary>
    public bool IsActive { get; }

    /// <summary>
    /// Получает количество фич в плане.
    /// </summary>
    public int FeaturesCount { get; }

    /// <summary>
    /// Получает дату создания.
    /// </summary>
    public DateTimeOffset CreatedAt { get; }
}
