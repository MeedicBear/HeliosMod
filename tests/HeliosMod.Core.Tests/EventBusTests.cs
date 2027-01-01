using HeliosMod.Core.Events;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace HeliosMod.Core.Tests;

public sealed class EventBusTests
{
    private sealed record PingEvent(string Value);

    [Fact]
    public async Task Publish_IsolatesExceptions_AndSupportsUnsubscribe()
    {
        var bus = new EventBus(NullLogger<EventBus>.Instance);
        var received = new List<string>();

        var sub1 = bus.Subscribe<PingEvent>((_, _) => throw new InvalidOperationException("boom"));
        var sub2 = bus.Subscribe<PingEvent>((e, _) =>
        {
            received.Add(e.Value);
            return Task.CompletedTask;
        });

        await bus.PublishAsync(new PingEvent("first"));
        Assert.Equal(["first"], received);

        sub2.Dispose();
        sub1.Dispose();

        await bus.PublishAsync(new PingEvent("second"));
        Assert.Equal(["first"], received);
    }
}
