using Ardalis.GuardClauses;
using Licensing.Domain.DomainEvents;
using Licensing.Domain.Entities.States;
using Licensing.Domain.Enums;
using Licensing.Domain.Exceptions;
using Licensing.Domain.ValueObjects;

namespace Licensing.Domain.Entities;

/// <summary>
/// Лицензия арендатора.
/// Управляет планом арендатора, trial периодом и статусом лицензии.
/// </summary>
public sealed class TenantLicense : IHasDomainEvents, IAuditableEntity
{
    private readonly List<IDomainEvent> _domainEvents = new List<IDomainEvent>();

    private TenantLicense()
    {
        // EF Core
        Status = LicenseStatus.Inactive;
    }

    /// <summary>
    /// Создает новую лицензию арендатора без плана (Inactive статус).
    /// </summary>
    /// <param name="id">Уникальный идентификатор лицензии.</param>
    /// <param name="tenantId">Идентификатор арендатора.</param>
    /// <param name="dateTimeProvider">Провайдер времени.</param>
    public TenantLicense(Guid id, TenantId tenantId, IDateTimeProvider? dateTimeProvider = null)
    {
        Id = Guard.Against.Default(id);
        TenantId = Guard.Against.Default(tenantId);
        PlanId = null;
        Status = LicenseStatus.Inactive;
        CreatedAt = dateTimeProvider?.UtcNow ?? DateTime.UtcNow;
        UpdatedAt = CreatedAt;
        TrialEndsAt = null;
        ExpiresAt = null;
    }

    /// <summary>
    /// Уникальный идентификатор лицензии.
    /// </summary>
    public Guid Id { get; private set; }

    /// <summary>
    /// Идентификатор арендатора.
    /// </summary>
    public TenantId TenantId { get; private set; } = null!;

    /// <summary>
    /// Идентификатор тарифного плана.
    /// </summary>
    public PlanId? PlanId { get; private set; }

    /// <summary>
    /// Статус лицензии.
    /// </summary>
    public LicenseStatus Status { get; private set; }

    /// <summary>
    /// Дата окончания trial периода (если активен).
    /// </summary>
    public DateTimeOffset? TrialEndsAt { get; private set; }

    /// <summary>
    /// Дата истечения лицензии (если установлена).
    /// </summary>
    public DateTimeOffset? ExpiresAt { get; private set; }

    /// <summary>
    /// Идентификатор пользователя, создавшего сущность.
    /// </summary>
    public Guid? CreatedBy { get; set; }

    /// <summary>
    /// Дата создания.
    /// </summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>
    /// Идентификатор пользователя, обновившего сущность.
    /// </summary>
    public Guid? UpdatedBy { get; set; }

    /// <summary>
    /// Дата последнего обновления.
    /// </summary>
    public DateTime? UpdatedAt { get; set; }

    /// <summary>
    /// Получает текущее состояние лицензии.
    /// </summary>
    private ILicenseState CurrentState
    {
        get => LicenseStateFactory.Create(Status);
    }

    /// <summary>
    /// Доменные события (явная реализация интерфейса).
    /// </summary>
    IReadOnlyCollection<IDomainEvent> IHasDomainEvents.DomainEvents => _domainEvents.AsReadOnly();

    /// <summary>
    /// Очищает доменные события (явная реализация интерфейса).
    /// </summary>
    void IHasDomainEvents.ClearDomainEvents() => _domainEvents.Clear();

    /// <summary>
    /// Устанавливает статус лицензии с проверкой валидности перехода через State Pattern.
    /// </summary>
    private void SetStatus(LicenseStatus newStatus)
    {
        var currentState = CurrentState;

        // Переход в Expired всегда разрешен
        if (newStatus == LicenseStatus.Expired)
        {
            Status = newStatus;
            return;
        }

        if (!currentState.CanTransitionTo(newStatus))
        {
            throw new LicenseStateTransitionException(
                Status.Name,
                newStatus.Name,
                TenantId.Value);
        }

        Status = newStatus;
    }

    /// <summary>
    /// Запускает trial период для арендатора.
    /// </summary>
    /// <param name="planId">Идентификатор плана.</param>
    /// <param name="trialDays">Количество дней trial периода.</param>
    public void StartTrial(PlanId planId, int trialDays)
    {
        Guard.Against.Default(planId);
        Guard.Against.NegativeOrZero(trialDays);

        var currentState = CurrentState;
        if (!currentState.CanStartTrial())
        {
            throw new LicenseOperationException("StartTrial", Status.Name, TenantId.Value);
        }

        PlanId = planId;
        SetStatus(LicenseStatus.Trial);
        TrialEndsAt = DateTimeOffset.UtcNow.AddDays(trialDays);
        ExpiresAt = null;
        UpdatedAt = DateTime.UtcNow;

        AddDomainEvent(new TrialStartedEvent(Id, TenantId.Value, PlanId.Value, TrialEndsAt.Value));
    }

    /// <summary>
    /// Назначает тарифный план арендатору (активирует лицензию).
    /// </summary>
    /// <param name="planId">Идентификатор плана.</param>
    /// <param name="expiresAt">Дата истечения лицензии (опционально).</param>
    public void AssignPlan(PlanId planId, DateTimeOffset? expiresAt = null)
    {
        Guard.Against.Default(planId);

        var currentState = CurrentState;
        if (!currentState.CanAssignPlan())
        {
            throw new LicenseOperationException("AssignPlan", Status.Name, TenantId.Value);
        }

        var previousPlanId = PlanId;
        PlanId = planId;
        SetStatus(LicenseStatus.Active);
        TrialEndsAt = null;
        ExpiresAt = expiresAt;
        var updatedAt = DateTime.UtcNow;
        UpdatedAt = updatedAt;

        if (previousPlanId is null || previousPlanId.Value != planId.Value)
        {
            var activatedAt = DateTimeOffset.UtcNow;
            if (previousPlanId is null)
            {
                AddDomainEvent(new LicenseActivatedEvent(Id, TenantId.Value, PlanId.Value, activatedAt));
            }
            else
            {
                // Определяем, это upgrade или downgrade (можно улучшить, сравнивая планы)
                AddDomainEvent(new LicenseUpgradedEvent(Id, TenantId.Value, PlanId.Value, previousPlanId.Value, activatedAt));
            }
        }
    }

    /// <summary>
    /// Приостанавливает лицензию арендатора.
    /// </summary>
    public void Suspend()
    {
        if (Status == LicenseStatus.Suspended)
        {
            return;
        }

        var currentState = CurrentState;
        if (!currentState.CanSuspend())
        {
            throw new LicenseOperationException("Suspend", Status.Name, TenantId.Value);
        }

        SetStatus(LicenseStatus.Suspended);
        var suspendedAt = DateTimeOffset.UtcNow;
        UpdatedAt = suspendedAt.DateTime;

        AddDomainEvent(new LicenseSuspendedEvent(Id, TenantId.Value, PlanId?.Value, suspendedAt));
    }

    /// <summary>
    /// Возобновляет лицензию арендатора.
    /// </summary>
    public void Resume()
    {
        var currentState = CurrentState;
        if (!currentState.CanResume())
        {
            throw new LicenseOperationException("Resume", Status.Name, TenantId.Value);
        }

        SetStatus(LicenseStatus.Active);
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Проверяет, истекла ли лицензия, и обновляет статус при необходимости.
    /// </summary>
    /// <returns>True, если лицензия истекла.</returns>
    public bool CheckExpiration()
    {
        if (Status == LicenseStatus.Expired || Status == LicenseStatus.Inactive)
        {
            return Status == LicenseStatus.Expired;
        }

        var now = DateTimeOffset.UtcNow;
        var nowDateTime = DateTime.UtcNow;

        // Проверяем trial период
        if (Status == LicenseStatus.Trial && TrialEndsAt.HasValue && now >= TrialEndsAt.Value)
        {
            SetStatus(LicenseStatus.Expired);
            UpdatedAt = nowDateTime;
            AddDomainEvent(new TrialEndedEvent(Id, TenantId.Value, PlanId?.Value, now));
            AddDomainEvent(new LicenseExpiredEvent(Id, TenantId.Value, PlanId?.Value, now));
            return true;
        }

        // Проверяем срок действия лицензии
        if (ExpiresAt.HasValue && now >= ExpiresAt.Value)
        {
            SetStatus(LicenseStatus.Expired);
            UpdatedAt = nowDateTime;
            AddDomainEvent(new LicenseExpiredEvent(Id, TenantId.Value, PlanId?.Value, now));
            return true;
        }

        return false;
    }

    /// <summary>
    /// Проверяет, активна ли лицензия (Active или Trial статус и не истекла).
    /// </summary>
    /// <returns>True, если лицензия активна.</returns>
    public bool IsActive()
    {
        CheckExpiration();
        return Status == LicenseStatus.Active || Status == LicenseStatus.Trial;
    }

    private void AddDomainEvent(IDomainEvent domainEvent) => _domainEvents.Add(domainEvent);
}
