using Shared.Messaging.Events;

namespace Shared.Messaging.Interfaces;

/// <summary>
/// Interface for publishing and subscribing to integration events
/// </summary>
public interface IEventBus
{
    Task PublishAsync<TEvent>(TEvent @event, CancellationToken cancellationToken = default)
        where TEvent : IntegrationEvent;
}
