namespace ByTheNumbers.Infrastructure.Configuration;

public class KafkaSettings
{
    public const string SectionName = "Kafka";
    public string BootstrapServers { get; set; } = "localhost:9092";
    public string GroupId { get; set; } = "btn-group";
    public bool Enabled { get; set; } = true;

    public ProducerSettings Producer { get; set; } = new();
    public ConsumerSettings Consumer { get; set; } = new();
}

public class ProducerSettings
{
    public int MessageTimeoutMs { get; set; } = 5000;
    public string Acks { get; set; } = "all";
    public bool EnableIdempotence { get; set; } = true;
}

public class ConsumerSettings
{
    public bool EnableAutoCommit { get; set; } = true;
    public string AutoOffsetReset { get; set; } = "earliest";
    public int SessionTimeoutMs { get; set; } = 45000;
}
