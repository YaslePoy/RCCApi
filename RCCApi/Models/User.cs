namespace RCCApi.Models;

public class User : DbEntity
{
    public string Username { get; set; }
    public string Email { get; set; }
    public string Password { get; set; }
    public string About { get; set; }
    public string Region { get; set; }
    public int Rating { get; set; }
}