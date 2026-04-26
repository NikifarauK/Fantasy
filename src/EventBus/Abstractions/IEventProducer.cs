using System.Threading;
using System.Threading.Tasks;
using EventBus.Events;

namespace EventBus.Abstractions;

public interface IEventProducer
{
    Task ProduceAsync<TEvent>(string topic, TEvent @event, CancellationToken token) where TEvent: IntegrationEvent;
}
