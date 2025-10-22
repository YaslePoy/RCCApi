using System.ComponentModel.DataAnnotations;

namespace RCCApi.Models;

public class Track
{
    [Key]
    public string Id { get; set; }
    public string Name { get; set; }
}