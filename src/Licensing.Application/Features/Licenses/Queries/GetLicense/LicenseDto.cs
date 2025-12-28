namespace Licensing.Application.Features.Licenses.Queries.GetLicense.Responses;

/// <summary>
/// DTO для лицензии арендатора.
/// </summary>
public sealed record LicenseDto
{
    /// <summary>
    /// Инициализирует новый экземпляр класса <see cref="LicenseDto"/>.
    /// </summary>
    /// <param name="id">Идентификатор лицензии.</param>
    /// <param name="tenantId">Идентификатор арендатора.</param>
    /// <param name="planId">Идентификатор плана.</param>
    /// <param name="status">Статус лицензии.</param>
    /// <param name="trialEndsAt">Дата окончания trial периода.</param>
    /// <param name="expiresAt">Дата истечения лицензии.</param>
    /// <param name="createdAt">Дата создания.</param>
    /// <param name="updatedAt">Дата обновления.</param>
    public LicenseDto(
        Guid id,
        Guid tenantId,
        Guid? planId,
        string status,
        DateTimeOffset? trialEndsAt,
        DateTimeOffset? expiresAt,
        DateTime createdAt,
        DateTime? updatedAt)
    {
        Id = id;
        TenantId = tenantId;
        PlanId = planId;
        Status = status;
        TrialEndsAt = trialEndsAt;
        ExpiresAt = expiresAt;
        CreatedAt = createdAt;
        UpdatedAt = updatedAt;
    }

    /// <summary>
    /// Получает идентификатор лицензии.
    /// </summary>
    public Guid Id { get; }

    /// <summary>
    /// Получает идентификатор арендатора.
    /// </summary>
    public Guid TenantId { get; }

    /// <summary>
    /// Получает идентификатор плана.
    /// </summary>
    public Guid? PlanId { get; }

    /// <summary>
    /// Получает статус лицензии.
    /// </summary>
    public string Status { get; }

    /// <summary>
    /// Получает дату окончания trial периода.
    /// </summary>
    public DateTimeOffset? TrialEndsAt { get; }

    /// <summary>
    /// Получает дату истечения лицензии.
    /// </summary>
    public DateTimeOffset? ExpiresAt { get; }

    /// <summary>
    /// Получает дату создания.
    /// </summary>
    public DateTime CreatedAt { get; }

    /// <summary>
    /// Получает дату обновления.
    /// </summary>
    public DateTime? UpdatedAt { get; }
}
