using System.ComponentModel.DataAnnotations.Schema;

namespace RCCApi.Models;

public class RaceResult : DbEntity
{
    [ForeignKey("Race")] public int RaceId { get; set; }
    public virtual Race Race { get; set; }

    [ForeignKey("User")] public int UserId { get; set; }
    public virtual User User { get; set; }

    public int FinishPosition { get; set; }
    public int RaitingDelta { get; set; }
}