namespace Licensing.Domain.DomainEvents;

/// <summary>
/// Событие обновления тарифного плана.
/// </summary>
public sealed class PlanUpdatedEvent : DomainEventBase
{
    /// <summary>
    /// Инициализирует новый экземпляр класса <see cref="PlanUpdatedEvent"/>.
    /// </summary>
    /// <param name="planId">Идентификатор плана.</param>
    /// <param name="planName">Название плана.</param>
    /// <param name="updatedAt">Дата обновления.</param>
    public PlanUpdatedEvent(Guid planId, string planName, DateTimeOffset updatedAt)
    {
        PlanId = planId;
        PlanName = planName;
        UpdatedAt = updatedAt;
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
    /// Дата обновления.
    /// </summary>
    public DateTimeOffset UpdatedAt { get; }
}
