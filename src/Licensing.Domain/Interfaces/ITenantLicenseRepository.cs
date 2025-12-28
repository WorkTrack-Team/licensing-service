using Licensing.Domain.Entities;
using Licensing.Domain.ValueObjects;

namespace Licensing.Domain.Interfaces;

/// <summary>
/// Репозиторий для работы с лицензиями арендаторов.
/// </summary>
public interface ITenantLicenseRepository
{
    /// <summary>
    /// Получает лицензию по идентификатору арендатора.
    /// </summary>
    /// <param name="tenantId">Идентификатор арендатора.</param>
    /// <param name="ct">Токен отмены операции.</param>
    /// <returns>Лицензия арендатора или null, если не найдена.</returns>
    public Task<TenantLicense?> GetByTenantIdAsync(TenantId tenantId, CancellationToken ct = default);

    /// <summary>
    /// Получает лицензию по идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор лицензии.</param>
    /// <param name="ct">Токен отмены операции.</param>
    /// <returns>Лицензия или null, если не найдена.</returns>
    public Task<TenantLicense?> GetByIdAsync(Guid id, CancellationToken ct = default);

    /// <summary>
    /// Получает все активные лицензии (Active или Trial статус).
    /// </summary>
    /// <param name="ct">Токен отмены операции.</param>
    /// <returns>Список активных лицензий.</returns>
    public Task<IReadOnlyList<TenantLicense>> GetActiveLicensesAsync(CancellationToken ct = default);

    /// <summary>
    /// Добавляет лицензию.
    /// </summary>
    /// <param name="license">Лицензия для добавления.</param>
    public void Add(TenantLicense license);

    /// <summary>
    /// Обновляет лицензию.
    /// </summary>
    /// <param name="license">Лицензия для обновления.</param>
    public void Update(TenantLicense license);

    /// <summary>
    /// Проверяет, используется ли план в лицензиях.
    /// </summary>
    /// <param name="planId">Идентификатор плана.</param>
    /// <param name="ct">Токен отмены операции.</param>
    /// <returns>True, если план используется в лицензиях, иначе false.</returns>
    public Task<bool> IsPlanUsedAsync(Guid planId, CancellationToken ct = default);
}
