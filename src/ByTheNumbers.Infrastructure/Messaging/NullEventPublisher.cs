using Microsoft.Extensions.Logging;
using ByTheNumbers.Domain.Interfaces.Messaging;

namespace ByTheNumbers.Infrastructure.Messaging;

public class NullEventPublisher : IEventPublisher
{
    private readonly ILogger<NullEventPublisher> _logger;

    public NullEventPublisher(ILogger<NullEventPublisher> logger)
    {
        _logger = logger;
    }

    public Task PublishAsync<T>(string topic, T @event) where T : class
    {
        _logger.LogDebug("Kafka disabled. Would publish to {Topic}: {EventType}", topic, typeof(T).Name);
        return Task.CompletedTask;
    }
}
