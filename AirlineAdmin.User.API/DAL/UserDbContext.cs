using Microsoft.EntityFrameworkCore;

namespace AirlineAdmin.User.API.DAL;

public class UserDbContext(DbContextOptions<UserDbContext> options):DbContext(options)
{

    public DbSet<Models.User> Users { get; set; } = null!;
    public DbSet<Models.RefreshToken> RefreshTokens { get; set; } = null!;
}