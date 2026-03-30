using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ByTheNumbers.Persistence.Entities;

[Table("betting_picks")]
public class BettingPickEntity
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    [Column("id")]
    public int Id { get; set; }

    [Required]
    [MaxLength(100)]
    [Column("sport")]
    public string Sport { get; set; } = string.Empty;

    [Required]
    [MaxLength(200)]
    [Column("home_team")]
    public string HomeTeam { get; set; } = string.Empty;

    [Required]
    [MaxLength(200)]
    [Column("away_team")]
    public string AwayTeam { get; set; } = string.Empty;

    [Column("commence_time")]
    public DateTime CommenceTime { get; set; }

    [Required]
    [MaxLength(200)]
    [Column("recommended_pick")]
    public string RecommendedPick { get; set; } = string.Empty;

    [Column("confidence_score")]
    public double ConfidenceScore { get; set; }

    [Column("reasoning")]
    public string Reasoning { get; set; } = string.Empty;

    [Column("factors")]
    public string FactorsJson { get; set; } = "[]";

    [Column("created_at")]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
