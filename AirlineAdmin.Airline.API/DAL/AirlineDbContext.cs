using Microsoft.EntityFrameworkCore;

namespace AirlineAdmin.Airline.API.DAL;

public class AirlineDbContext:DbContext
{
    public AirlineDbContext(DbContextOptions<AirlineDbContext> options) : base(options)
    {
        AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true); // Necessary when using datetime, TODO, find way around this.
    }

    public DbSet<Models.Airline> Airlines { get; set; } = null!;
}