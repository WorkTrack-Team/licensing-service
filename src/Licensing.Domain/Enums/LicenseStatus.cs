using Ardalis.SmartEnum;

namespace Licensing.Domain.Enums;

/// <summary>
/// Статус лицензии арендатора.
/// </summary>
public sealed class LicenseStatus : SmartEnum<LicenseStatus>
{
    /// <summary>
    /// Лицензия не активирована.
    /// </summary>
    public static readonly LicenseStatus Inactive = new LicenseStatus(nameof(Inactive), 0);

    /// <summary>
    /// Trial период активен.
    /// </summary>
    public static readonly LicenseStatus Trial = new LicenseStatus(nameof(Trial), 1);

    /// <summary>
    /// Лицензия активна.
    /// </summary>
    public static readonly LicenseStatus Active = new LicenseStatus(nameof(Active), 2);

    /// <summary>
    /// Лицензия приостановлена.
    /// </summary>
    public static readonly LicenseStatus Suspended = new LicenseStatus(nameof(Suspended), 3);

    /// <summary>
    /// Лицензия истекла.
    /// </summary>
    public static readonly LicenseStatus Expired = new LicenseStatus(nameof(Expired), 4);

    private LicenseStatus(string name, int value)
        : base(name, value)
    {
    }
}
