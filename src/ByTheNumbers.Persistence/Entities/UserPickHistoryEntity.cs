using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ByTheNumbers.Persistence.Entities;

[Table("user_pick_history")]
public class UserPickHistoryEntity
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    [Column("id")]
    public int Id { get; set; }

    [Column("pick_id")]
    public int PickId { get; set; }

    [ForeignKey("PickId")]
    public BettingPickEntity? Pick { get; set; }

    [Column("viewed_at")]
    public DateTime ViewedAt { get; set; } = DateTime.UtcNow;

    [MaxLength(100)]
    [Column("result")]
    public string? Result { get; set; }
}
