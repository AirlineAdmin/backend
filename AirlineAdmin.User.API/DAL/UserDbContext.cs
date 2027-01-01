using Microsoft.EntityFrameworkCore;

namespace AirlineAdmin.User.API.DAL;

public class UserDbContext:DbContext
{
    public UserDbContext(DbContextOptions<UserDbContext> options) : base(options)
    {
        AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true); // Necessary when using datetime, TODO, find way around this.
    }
    
    public DbSet<Models.User> Users { get; set; } = null!;
    public DbSet<Models.RefreshToken> RefreshTokens { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Models.RefreshToken>().HasIndex(rt => rt.Token).IsUnique();
    }

}