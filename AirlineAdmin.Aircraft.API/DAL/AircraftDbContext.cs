using Microsoft.EntityFrameworkCore;

namespace AirlineAdmin.Aircraft.API.DAL;

public class AircraftDbContext(DbContextOptions<AircraftDbContext> options): DbContext(options)
{
    public DbSet<Models.Aircraft> Aircraft { get; set; } = null!;
}