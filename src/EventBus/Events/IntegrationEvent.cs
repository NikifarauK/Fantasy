using System;

namespace EventBus.Events;

public abstract class IntegrationEvent
{
    protected IntegrationEvent()
    {
        var now = DateTimeOffset.UtcNow;
        Id = Guid.CreateVersion7(now);
        Timestamp = now;
    }

    public Guid Id { get; init; }

    public DateTimeOffset Timestamp { get; init; }
}
