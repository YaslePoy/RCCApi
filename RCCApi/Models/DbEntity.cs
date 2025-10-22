using System.ComponentModel.DataAnnotations;

namespace RCCApi.Models;

public class DbEntity
{
    [Key]
    public int Id { get; set; }
}