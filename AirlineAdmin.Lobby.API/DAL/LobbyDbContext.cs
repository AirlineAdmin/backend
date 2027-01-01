using Microsoft.EntityFrameworkCore;

namespace AirlineAdmin.Lobby.API.DAL;

public class LobbyDbContext:DbContext
{
    public DbSet<Models.Lobby> Lobbies { get; set; } = null!;
}