namespace Licensing.Domain.Exceptions;

/// <summary>
/// Исключение, возникающее при попытке выполнить операцию с лицензией в недопустимом состоянии.
/// </summary>
public sealed class LicenseOperationException : Exception
{
    /// <summary>
    /// Инициализирует новый экземпляр класса <see cref="LicenseOperationException"/>.
    /// </summary>
    public LicenseOperationException()
    {
    }

    /// <summary>
    /// Инициализирует новый экземпляр класса <see cref="LicenseOperationException"/>.
    /// </summary>
    /// <param name="message">Сообщение об ошибке.</param>
    public LicenseOperationException(string message)
        : base(message)
    {
    }

    /// <summary>
    /// Инициализирует новый экземпляр класса <see cref="LicenseOperationException"/>.
    /// </summary>
    /// <param name="message">Сообщение об ошибке.</param>
    /// <param name="innerException">Внутреннее исключение.</param>
    public LicenseOperationException(string message, Exception innerException)
        : base(message, innerException)
    {
    }

    /// <summary>
    /// Инициализирует новый экземпляр класса <see cref="LicenseOperationException"/>.
    /// </summary>
    /// <param name="operation">Название операции.</param>
    /// <param name="currentStatus">Текущий статус лицензии.</param>
    /// <param name="tenantId">Идентификатор арендатора.</param>
    public LicenseOperationException(string operation, string currentStatus, Guid tenantId)
        : base($"Невозможно выполнить операцию '{operation}' для лицензии арендатора {tenantId} в статусе '{currentStatus}'.")
    {
        Operation = operation;
        CurrentStatus = currentStatus;
        TenantId = tenantId;
    }

    /// <summary>
    /// Название операции.
    /// </summary>
    public string? Operation { get; }

    /// <summary>
    /// Текущий статус лицензии.
    /// </summary>
    public string? CurrentStatus { get; }

    /// <summary>
    /// Идентификатор арендатора.
    /// </summary>
    public Guid TenantId { get; }
}
