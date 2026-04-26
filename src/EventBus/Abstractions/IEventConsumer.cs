using System.Threading;
using System.Threading.Tasks;
using EventBus.Events;

namespace EventBus.Abstractions;

public interface IEventConsumer
{
    Task ConsumeAsync<TEvent>(string topic, TEvent@event, CancellationToken token) where TEvent: IntegrationEvent;
}
