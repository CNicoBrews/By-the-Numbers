namespace ByTheNumbers.Domain.Events;

public class PickComputedEvent
{
    public string Sport { get; set; } = string.Empty;
    public string HomeTeam { get; set; } = string.Empty;
    public string AwayTeam { get; set; } = string.Empty;
    public string RecommendedPick { get; set; } = string.Empty;
    public double ConfidenceScore { get; set; }
    public DateTime CommenceTime { get; set; }
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;
}
