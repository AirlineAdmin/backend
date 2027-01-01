using AirlineAdmin.Lobby.API.DAL;
using Microsoft.EntityFrameworkCore;

namespace AirlineAdmin.Lobby.API.Repositories;

public class LobbyRepository(LobbyDbContext dbContext): ILobbyRepository
{
    public async Task<Models.Lobby> GetLobbyByIdAsync(Guid id)
    {
        return await dbContext.Lobbies.FirstAsync(l => l.Id.Equals(id));
    }

    public async Task<Models.Lobby> SearchForLobbyByNameAsync(string prefix)
    {
        throw new NotImplementedException();
    }

    public async Task<IEnumerable<Models.Lobby>> GetPublicLobbiesAsync(int limit = 50)
    {
        return await dbContext.Lobbies.Where(l => l.IsPublic).OrderByDescending(l => l.Id).Take(limit).ToListAsync();
    }

    public async Task<bool> AddAirlineToLobbyAsync(Guid lobbyId, Guid airlineId)
    {
        throw new NotImplementedException(); // I want to implement the airline microservice before this.
    }

    public async Task<bool> UpdateLobbyTimeAsync(Guid lobbyId, DateOnly newTime)
    {
        try
        {
            var lobby = await dbContext.Lobbies.FirstAsync(l => l.Id.Equals(lobbyId));
            lobby.CurrentDate = newTime;
            await dbContext.SaveChangesAsync();
            return true;
        }
        catch (InvalidOperationException)
        {
            return false;
        }
    }

    public async Task<bool> SaveLobbyAsync(Models.Lobby lobby)
    {
        try
        {
            await dbContext.Lobbies.AddAsync(lobby);
            await dbContext.SaveChangesAsync();
            return true;
        }
        catch (Exception)
        {
            return false;
        }
    }

    public async Task<bool> DeleteLobbyAsync(Guid lobbyId)
    {
        try
        {
            var lobby = await dbContext.Lobbies.FirstAsync(l => l.Id.Equals(lobbyId));
            dbContext.Lobbies.Remove(lobby);
            await dbContext.SaveChangesAsync();
            return true;
        }
        catch (InvalidOperationException)
        {
            return false;
        }
        // TODO, add more detailed exception handling, in a rush rn, so not viable.
    }
}