using System.Text.Json;
using Confluent.Kafka;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using ByTheNumbers.Domain.Interfaces.Messaging;
using ByTheNumbers.Infrastructure.Configuration;

namespace ByTheNumbers.Infrastructure.Messaging;

public class KafkaEventPublisher : IEventPublisher, IDisposable
{
    private readonly IProducer<string, string> _producer;
    private readonly ILogger<KafkaEventPublisher> _logger;
    private readonly bool _enabled;

    public KafkaEventPublisher(IOptions<KafkaSettings> settings, ILogger<KafkaEventPublisher> logger)
    {
        _logger = logger;
        _enabled = settings.Value.Enabled;

        var config = new ProducerConfig
        {
            BootstrapServers = settings.Value.BootstrapServers,
            MessageTimeoutMs = settings.Value.Producer.MessageTimeoutMs,
            Acks = Enum.Parse<Acks>(settings.Value.Producer.Acks, ignoreCase: true),
            EnableIdempotence = settings.Value.Producer.EnableIdempotence
        };

        _producer = new ProducerBuilder<string, string>(config)
            .SetErrorHandler((_, e) => _logger.LogError("Kafka producer error: {Error}", e.Reason))
            .SetLogHandler((_, log) => _logger.LogDebug("Kafka: {Message}", log.Message))
            .Build();
    }

    public async Task PublishAsync<T>(string topic, T @event) where T : class
    {
        if (!_enabled)
        {
            _logger.LogDebug("Kafka disabled, skipping publish to {Topic}", topic);
            return;
        }

        try
        {
            var key = Guid.NewGuid().ToString();
            var value = JsonSerializer.Serialize(@event, new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            });

            var message = new Message<string, string>
            {
                Key = key,
                Value = value,
                Timestamp = new Timestamp(DateTime.UtcNow)
            };

            var result = await _producer.ProduceAsync(topic, message);
            _logger.LogInformation(
                "Published event to {Topic} [partition {Partition}, offset {Offset}]",
                topic, result.Partition.Value, result.Offset.Value);
        }
        catch (ProduceException<string, string> ex)
        {
            _logger.LogError(ex, "Failed to publish event to Kafka topic {Topic}", topic);
        }
    }

    public void Dispose()
    {
        _producer?.Flush(TimeSpan.FromSeconds(5));
        _producer?.Dispose();
    }
}
