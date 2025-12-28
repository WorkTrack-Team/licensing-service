using Licensing.Domain.Enums;

namespace Licensing.Domain.Entities.States;

/// <summary>
/// Состояние приостановленной лицензии.
/// </summary>
internal sealed class SuspendedLicenseState : ILicenseState
{
    /// <summary>
    /// Единственный экземпляр состояния.
    /// </summary>
    public static readonly SuspendedLicenseState Instance = new SuspendedLicenseState();

    private SuspendedLicenseState()
    {
    }

    /// <summary>
    /// Статус лицензии, соответствующий этому состоянию.
    /// </summary>
    public LicenseStatus Status => LicenseStatus.Suspended;

    /// <summary>
    /// Проверяет, может ли лицензия перейти в указанное состояние.
    /// </summary>
    /// <param name="targetStatus">Целевой статус для перехода.</param>
    /// <returns>True, если переход разрешен, иначе False.</returns>
    public bool CanTransitionTo(LicenseStatus targetStatus) =>
        targetStatus == LicenseStatus.Active ||
        targetStatus == LicenseStatus.Expired;

    /// <summary>
    /// Проверяет, можно ли запустить trial период.
    /// </summary>
    /// <returns>True, если можно запустить trial период, иначе False.</returns>
    public bool CanStartTrial() => false;

    /// <summary>
    /// Проверяет, можно ли назначить план.
    /// </summary>
    /// <returns>True, если можно назначить план, иначе False.</returns>
    public bool CanAssignPlan() => false;

    /// <summary>
    /// Проверяет, можно ли приостановить лицензию.
    /// </summary>
    /// <returns>True, если можно приостановить лицензию, иначе False.</returns>
    public bool CanSuspend() => false;

    /// <summary>
    /// Проверяет, можно ли возобновить лицензию.
    /// </summary>
    /// <returns>True, если можно возобновить лицензию, иначе False.</returns>
    public bool CanResume() => true;
}
