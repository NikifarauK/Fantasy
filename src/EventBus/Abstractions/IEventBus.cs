using System.Threading;
using System.Threading.Tasks;
using EventBus.Events;

namespace EventBus.Abstractions;

public interface IEventBus
{
    Task PublishEventAsync<TEvent>(TEvent @event, CancellationToken token) where TEvent : IntegrationEvent;
    Task SubscribeAsync<TEvent>(TEvent @event, CancellationToken token) where TEvent : IntegrationEvent;
}