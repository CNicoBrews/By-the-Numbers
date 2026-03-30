using System.Text.Json;
using Confluent.Kafka;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using ByTheNumbers.Domain.Events;
using ByTheNumbers.Infrastructure.Configuration;

namespace ByTheNumbers.Infrastructure.Messaging;

public class KafkaConsumerService : BackgroundService
{
    private readonly ILogger<KafkaConsumerService> _logger;
    private readonly KafkaSettings _settings;
    private readonly string[] _topics = {
        "btn.odds.updated",
        "btn.picks.computed",
        "btn.stats.requested"
    };

    public KafkaConsumerService(IOptions<KafkaSettings> settings, ILogger<KafkaConsumerService> logger)
    {
        _logger = logger;
        _settings = settings.Value;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        if (!_settings.Enabled)
        {
            _logger.LogInformation("Kafka consumer is disabled");
            return;
        }

        await Task.Yield(); // Don't block startup

        var config = new ConsumerConfig
        {
            BootstrapServers = _settings.BootstrapServers,
            GroupId = _settings.GroupId,
            EnableAutoCommit = _settings.Consumer.EnableAutoCommit,
            AutoOffsetReset = Enum.Parse<AutoOffsetReset>(_settings.Consumer.AutoOffsetReset, ignoreCase: true),
            SessionTimeoutMs = _settings.Consumer.SessionTimeoutMs
        };

        using var consumer = new ConsumerBuilder<string, string>(config)
            .SetErrorHandler((_, e) => _logger.LogError("Kafka consumer error: {Error}", e.Reason))
            .Build();

        consumer.Subscribe(_topics);
        _logger.LogInformation("Kafka consumer started, subscribed to: {Topics}", string.Join(", ", _topics));

        try
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    var result = consumer.Consume(stoppingToken);

                    if (result?.Message?.Value == null)
                        continue;

                    _logger.LogInformation(
                        "Consumed message from {Topic} [partition {Partition}, offset {Offset}]",
                        result.Topic, result.Partition.Value, result.Offset.Value);

                    await HandleMessageAsync(result.Topic, result.Message.Value);
                }
                catch (ConsumeException ex)
                {
                    _logger.LogError(ex, "Kafka consume error");
                }
            }
        }
        catch (OperationCanceledException)
        {
            _logger.LogInformation("Kafka consumer shutting down");
        }
        finally
        {
            consumer.Close();
        }
    }

    private Task HandleMessageAsync(string topic, string messageValue)
    {
        switch (topic)
        {
            case "btn.odds.updated":
                var oddsEvent = JsonSerializer.Deserialize<OddsUpdatedEvent>(messageValue,
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                _logger.LogInformation(
                    "Odds updated: {Sport} - {Home} vs {Away} ({BookmakerCount} bookmakers)",
                    oddsEvent?.Sport, oddsEvent?.HomeTeam, oddsEvent?.AwayTeam, oddsEvent?.BookmakerCount);
                break;

            case "btn.picks.computed":
                var pickEvent = JsonSerializer.Deserialize<PickComputedEvent>(messageValue,
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                _logger.LogInformation(
                    "Pick computed: {RecommendedPick} for {Home} vs {Away} (confidence: {Confidence}%)",
                    pickEvent?.RecommendedPick, pickEvent?.HomeTeam, pickEvent?.AwayTeam, pickEvent?.ConfidenceScore);
                break;

            case "btn.stats.requested":
                var statsEvent = JsonSerializer.Deserialize<StatsRequestedEvent>(messageValue,
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                _logger.LogInformation(
                    "Stats requested: {TeamName} (found: {Found})",
                    statsEvent?.TeamName, statsEvent?.Found);
                break;

            default:
                _logger.LogWarning("Unknown topic: {Topic}", topic);
                break;
        }

        return Task.CompletedTask;
    }
}
