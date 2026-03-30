namespace ByTheNumbers.Domain.Models;

public class TeamStats
{
    public string TeamName { get; set; } = string.Empty;
    public int GamesPlayed { get; set; }
    public int Wins { get; set; }
    public int Losses { get; set; }
    public double WinPercentage { get; set; }
    public double PointsPerGame { get; set; }
    public double PointsAllowedPerGame { get; set; }
    public int HomeWins { get; set; }
    public int HomeLosses { get; set; }
    public double HomeWinPercentage { get; set; }
    public int AwayWins { get; set; }
    public int AwayLosses { get; set; }
    public double AwayWinPercentage { get; set; }
}
