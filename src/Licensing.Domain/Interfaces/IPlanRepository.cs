using Licensing.Domain.Entities;

namespace Licensing.Domain.Interfaces;

/// <summary>
/// Репозиторий для работы с тарифными планами.
/// </summary>
public interface IPlanRepository
{
    /// <summary>
    /// Получает план по идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор плана.</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    /// <returns>План или null, если не найден.</returns>
    Task<Plan?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Получает все планы.
    /// </summary>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    /// <returns>Список всех планов.</returns>
    Task<IReadOnlyList<Plan>> GetAllAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Получает активные планы.
    /// </summary>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    /// <returns>Список активных планов.</returns>
    Task<IReadOnlyList<Plan>> GetActivePlansAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Получает планы с пагинацией.
    /// </summary>
    /// <param name="skip">Количество элементов для пропуска.</param>
    /// <param name="take">Количество элементов для взятия.</param>
    /// <param name="isActive">Фильтр по активности (null - все планы).</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    /// <returns>Список планов.</returns>
    Task<IReadOnlyList<Plan>> GetPagedAsync(int skip, int take, bool? isActive = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// Получает общее количество планов.
    /// </summary>
    /// <param name="isActive">Фильтр по активности (null - все планы).</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    /// <returns>Общее количество планов.</returns>
    Task<int> GetCountAsync(bool? isActive = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// Добавляет план.
    /// </summary>
    /// <param name="plan">План для добавления.</param>
    void Add(Plan plan);

    /// <summary>
    /// Обновляет план.
    /// </summary>
    /// <param name="plan">План для обновления.</param>
    void Update(Plan plan);

    /// <summary>
    /// Удаляет план.
    /// </summary>
    /// <param name="plan">План для удаления.</param>
    void Remove(Plan plan);
}
