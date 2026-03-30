namespace ByTheNumbers.Infrastructure.Configuration;

public class RedisSettings
{
    public const string SectionName = "Redis";
    public string ConnectionString { get; set; } = "localhost:6379";
    public bool Enabled { get; set; } = true;
    public string InstanceName { get; set; } = "btn:";
    public CacheExpirationSettings Expiration { get; set; } = new();
}

public class CacheExpirationSettings
{
    public int SportsListMinutes { get; set; } = 60;
    public int OddsMinutes { get; set; } = 5;
    public int TeamStatsMinutes { get; set; } = 30;
    public int PicksMinutes { get; set; } = 10;
}
