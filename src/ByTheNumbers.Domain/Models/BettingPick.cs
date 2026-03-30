namespace ByTheNumbers.Domain.Models;

public class BettingPick
{
    public string Sport { get; set; } = string.Empty;
    public string HomeTeam { get; set; } = string.Empty;
    public string AwayTeam { get; set; } = string.Empty;
    public DateTime CommenceTime { get; set; }
    public string RecommendedPick { get; set; } = string.Empty;
    public double ConfidenceScore { get; set; }
    public string Reasoning { get; set; } = string.Empty;
    public List<string> Factors { get; set; } = new();
}
