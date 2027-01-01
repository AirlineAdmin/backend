using Microsoft.EntityFrameworkCore;

namespace AirlineAdmin.Lobby.API.DAL;

public class LobbyDbContext:DbContext
{
    public LobbyDbContext(DbContextOptions<LobbyDbContext> options) : base(options)
    {
        AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true); // Necessary when using datetime, TODO, find way around this.
    }
    
    public DbSet<Models.Lobby> Lobbies { get; set; } = null!;
}