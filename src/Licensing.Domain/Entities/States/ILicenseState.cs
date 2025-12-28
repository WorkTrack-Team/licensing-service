using Licensing.Domain.Enums;

namespace Licensing.Domain.Entities.States;

/// <summary>
/// Интерфейс состояния лицензии.
/// </summary>
internal interface ILicenseState
{
    /// <summary>
    /// Статус лицензии, соответствующий этому состоянию.
    /// </summary>
    LicenseStatus Status { get; }

    /// <summary>
    /// Проверяет, может ли лицензия перейти в указанное состояние.
    /// </summary>
    /// <param name="targetStatus">Целевой статус для перехода.</param>
    /// <returns>True, если переход разрешен, иначе False.</returns>
    bool CanTransitionTo(LicenseStatus targetStatus);

    /// <summary>
    /// Проверяет, можно ли запустить trial период.
    /// </summary>
    /// <returns>True, если можно запустить trial период, иначе False.</returns>
    bool CanStartTrial();

    /// <summary>
    /// Проверяет, можно ли назначить план.
    /// </summary>
    /// <returns>True, если можно назначить план, иначе False.</returns>
    bool CanAssignPlan();

    /// <summary>
    /// Проверяет, можно ли приостановить лицензию.
    /// </summary>
    /// <returns>True, если можно приостановить лицензию, иначе False.</returns>
    bool CanSuspend();

    /// <summary>
    /// Проверяет, можно ли возобновить лицензию.
    /// </summary>
    /// <returns>True, если можно возобновить лицензию, иначе False.</returns>
    bool CanResume();
}
