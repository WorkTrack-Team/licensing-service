using Licensing.Domain.Enums;

namespace Licensing.Domain.Entities.States;

/// <summary>
/// Фабрика для создания состояний лицензии на основе статуса.
/// </summary>
internal static class LicenseStateFactory
{
    /// <summary>
    /// Создает состояние лицензии на основе статуса.
    /// </summary>
    /// <param name="status">Статус лицензии.</param>
    /// <returns>Соответствующее состояние лицензии.</returns>
    internal static ILicenseState Create(LicenseStatus status) =>
        status.Name switch
        {
            nameof(LicenseStatus.Inactive) => InactiveLicenseState.Instance,
            nameof(LicenseStatus.Trial) => TrialLicenseState.Instance,
            nameof(LicenseStatus.Active) => ActiveLicenseState.Instance,
            nameof(LicenseStatus.Suspended) => SuspendedLicenseState.Instance,
            nameof(LicenseStatus.Expired) => ExpiredLicenseState.Instance,
            _ => throw new ArgumentException($"Unknown license status: {status.Name}", nameof(status)),
        };
}
