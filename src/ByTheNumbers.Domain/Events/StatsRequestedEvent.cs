namespace ByTheNumbers.Domain.Events;

public class StatsRequestedEvent
{
    public string TeamName { get; set; } = string.Empty;
    public bool Found { get; set; }
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;
}
