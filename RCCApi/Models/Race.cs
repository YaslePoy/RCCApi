using System.ComponentModel.DataAnnotations.Schema;

namespace RCCApi.Models;

public class Race : DbEntity
{
    [ForeignKey("Track")]
    public string TrackId { get; set; }
    public virtual Track Track { get; set; }
    public DateTime StartTime { get; set; }
}