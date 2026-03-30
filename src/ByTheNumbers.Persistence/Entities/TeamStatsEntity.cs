using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ByTheNumbers.Persistence.Entities;

[Table("team_stats")]
public class TeamStatsEntity
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    [Column("id")]
    public int Id { get; set; }

    [Required]
    [MaxLength(200)]
    [Column("team_name")]
    public string TeamName { get; set; } = string.Empty;

    [Required]
    [MaxLength(100)]
    [Column("sport")]
    public string Sport { get; set; } = string.Empty;

    [Column("games_played")]
    public int GamesPlayed { get; set; }

    [Column("wins")]
    public int Wins { get; set; }

    [Column("losses")]
    public int Losses { get; set; }

    [Column("win_percentage")]
    public double WinPercentage { get; set; }

    [Column("points_per_game")]
    public double PointsPerGame { get; set; }

    [Column("points_allowed_per_game")]
    public double PointsAllowedPerGame { get; set; }

    [Column("home_wins")]
    public int HomeWins { get; set; }

    [Column("home_losses")]
    public int HomeLosses { get; set; }

    [Column("home_win_percentage")]
    public double HomeWinPercentage { get; set; }

    [Column("away_wins")]
    public int AwayWins { get; set; }

    [Column("away_losses")]
    public int AwayLosses { get; set; }

    [Column("away_win_percentage")]
    public double AwayWinPercentage { get; set; }

    [Column("season")]
    [MaxLength(20)]
    public string Season { get; set; } = string.Empty;

    [Column("last_updated")]
    public DateTime LastUpdated { get; set; } = DateTime.UtcNow;
}
