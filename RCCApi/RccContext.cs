using Microsoft.EntityFrameworkCore;
using RCCApi.Models;

namespace RCCApi;

public class RccContext(DbContextOptions options) : DbContext(options)
{
    public DbSet<User> Users { get; set; }
    public DbSet<Record>  Records { get; set; }
    public DbSet<RaceResult> RaceResults { get; set; }
    public DbSet<Race> Races { get; set; }
    public DbSet<Track> Tracks { get; set; }
}