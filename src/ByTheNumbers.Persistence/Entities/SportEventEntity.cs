using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ByTheNumbers.Persistence.Entities;

[Table("sport_events")]
public class SportEventEntity
{
    [Key]
    [MaxLength(100)]
    [Column("external_id")]
    public string ExternalId { get; set; } = string.Empty;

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

    [Column("odds_json")]
    public string OddsJson { get; set; } = "[]";

    [Column("last_updated")]
    public DateTime LastUpdated { get; set; } = DateTime.UtcNow;
}
