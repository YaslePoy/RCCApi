using System.ComponentModel.DataAnnotations.Schema;

namespace RCCApi.Models;

public class Record : DbEntity
{
    [ForeignKey("User")]
    public int UserId { get; set; }
    public virtual User User { get; set; }
    [ForeignKey("Track")]
    public string TrackId { get; set; }
    public virtual Track Track { get; set; }
    public double LapTime { get; set; }
    public byte[] Replay { get; set; }
}