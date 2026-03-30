namespace ByTheNumbers.Domain.Events;

public class OddsUpdatedEvent
{
    public string EventId { get; set; } = string.Empty;
    public string Sport { get; set; } = string.Empty;
    public string HomeTeam { get; set; } = string.Empty;
    public string AwayTeam { get; set; } = string.Empty;
    public DateTime CommenceTime { get; set; }
    public int BookmakerCount { get; set; }
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;
}
