namespace Licensing.Domain.DomainEvents;

/// <summary>
/// Событие создания тарифного плана.
/// </summary>
public sealed class PlanCreatedEvent : DomainEventBase
{
    /// <summary>
    /// Инициализирует новый экземпляр класса <see cref="PlanCreatedEvent"/>.
    /// </summary>
    /// <param name="planId">Идентификатор плана.</param>
    /// <param name="planName">Название плана.</param>
    /// <param name="createdAt">Дата создания.</param>
    public PlanCreatedEvent(Guid planId, string planName, DateTimeOffset createdAt)
    {
        PlanId = planId;
        PlanName = planName;
        CreatedAt = createdAt;
    }

    /// <summary>
    /// Идентификатор плана.
    /// </summary>
    public Guid PlanId { get; }

    /// <summary>
    /// Название плана.
    /// </summary>
    public string PlanName { get; }

    /// <summary>
    /// Дата создания.
    /// </summary>
    public DateTimeOffset CreatedAt { get; }
}
