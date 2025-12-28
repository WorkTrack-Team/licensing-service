namespace Licensing.Domain.Exceptions;

/// <summary>
/// Исключение, возникающее при попытке перехода лицензии в недопустимое состояние.
/// </summary>
public sealed class LicenseStateTransitionException : Exception
{
    /// <summary>
    /// Инициализирует новый экземпляр класса <see cref="LicenseStateTransitionException"/>.
    /// </summary>
    public LicenseStateTransitionException()
    {
    }

    /// <summary>
    /// Инициализирует новый экземпляр класса <see cref="LicenseStateTransitionException"/>.
    /// </summary>
    /// <param name="message">Сообщение об ошибке.</param>
    public LicenseStateTransitionException(string message)
        : base(message)
    {
    }

    /// <summary>
    /// Инициализирует новый экземпляр класса <see cref="LicenseStateTransitionException"/>.
    /// </summary>
    /// <param name="message">Сообщение об ошибке.</param>
    /// <param name="innerException">Внутреннее исключение.</param>
    public LicenseStateTransitionException(string message, Exception innerException)
        : base(message, innerException)
    {
    }

    /// <summary>
    /// Инициализирует новый экземпляр класса <see cref="LicenseStateTransitionException"/>.
    /// </summary>
    /// <param name="currentStatus">Текущий статус лицензии.</param>
    /// <param name="targetStatus">Целевой статус лицензии.</param>
    /// <param name="tenantId">Идентификатор арендатора.</param>
    public LicenseStateTransitionException(string currentStatus, string targetStatus, Guid tenantId)
        : base($"Невозможно перевести лицензию арендатора {tenantId} из статуса '{currentStatus}' в статус '{targetStatus}'.")
    {
        CurrentStatus = currentStatus;
        TargetStatus = targetStatus;
        TenantId = tenantId;
    }

    /// <summary>
    /// Текущий статус лицензии.
    /// </summary>
    public string? CurrentStatus { get; }

    /// <summary>
    /// Целевой статус лицензии.
    /// </summary>
    public string? TargetStatus { get; }

    /// <summary>
    /// Идентификатор арендатора.
    /// </summary>
    public Guid TenantId { get; }
}
