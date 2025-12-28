namespace Licensing.Application.Services;

using Licensing.Domain.ValueObjects;

/// <summary>
/// Сервис для проверки доступа к фичам лицензии.
/// </summary>
public interface IFeatureAccessService
{
    /// <summary>
    /// Проверяет, имеет ли арендатор доступ к указанной фиче.
    /// </summary>
    /// <param name="tenantId">Идентификатор арендатора.</param>
    /// <param name="featureKey">Ключ фичи.</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    /// <returns>True, если доступ есть; False и причина отказа, если доступа нет.</returns>
    Task<(bool HasAccess, string? Reason)> CheckFeatureAccessAsync(
        TenantId tenantId,
        FeatureKey featureKey,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Проверяет, имеет ли арендатор доступ ко всем указанным фичам.
    /// </summary>
    /// <param name="tenantId">Идентификатор арендатора.</param>
    /// <param name="featureKeys">Ключи фич.</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    /// <returns>True, если доступ есть ко всем фичам; False и причина отказа, если доступа нет.</returns>
    Task<(bool HasAccess, string? Reason)> CheckAllFeaturesAccessAsync(
        TenantId tenantId,
        IReadOnlyList<FeatureKey> featureKeys,
        CancellationToken cancellationToken = default);
}
