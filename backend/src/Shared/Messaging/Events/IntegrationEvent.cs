namespace Shared.Messaging.Events;

/// <summary>
/// Base class for all integration events that flow between services
/// </summary>
public abstract class IntegrationEvent
{
    public Guid EventId { get; } = Guid.NewGuid();
    public DateTime OccurredAt { get; } = DateTime.UtcNow;
}
