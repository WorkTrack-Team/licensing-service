using Licensing.Domain.Enums;

namespace Licensing.Domain.Entities.States;

/// <summary>
/// Состояние лицензии в trial периоде.
/// </summary>
internal sealed class TrialLicenseState : ILicenseState
{
    /// <summary>
    /// Единственный экземпляр состояния.
    /// </summary>
    public static readonly TrialLicenseState Instance = new TrialLicenseState();

    private TrialLicenseState()
    {
    }

    /// <summary>
    /// Статус лицензии, соответствующий этому состоянию.
    /// </summary>
    public LicenseStatus Status => LicenseStatus.Trial;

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
    public bool CanAssignPlan() => true;

    /// <summary>
    /// Проверяет, можно ли приостановить лицензию.
    /// </summary>
    /// <returns>True, если можно приостановить лицензию, иначе False.</returns>
    public bool CanSuspend() => false;

    /// <summary>
    /// Проверяет, можно ли возобновить лицензию.
    /// </summary>
    /// <returns>True, если можно возобновить лицензию, иначе False.</returns>
    public bool CanResume() => false;
}
