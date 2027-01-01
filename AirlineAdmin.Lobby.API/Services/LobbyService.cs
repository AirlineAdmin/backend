using AirlineAdmin.Lobby.API.Repositories;
using AirlineAdmin.Shared.DTOs.Lobby;

namespace AirlineAdmin.Lobby.API.Services;

public class LobbyService(ILobbyRepository lobbyRepository)
{
    /// <summary>
    /// Gets a lobby by its id
    /// </summary>
    /// <param name="id">the lobby's id</param>
    /// <returns><see cref="Models.Lobby"/></returns>
    public async Task<Models.Lobby> GetLobbyByIdAsync(Guid id)
    {
        return await lobbyRepository.GetLobbyByIdAsync(id);
    }

    /// <summary>
    /// Gets 50 (by default) public lobbies, ordered descending by creation time. 
    /// </summary>
    /// <returns>An <see cref="IEnumerable{T}"/> of public <see cref="Models.Lobby"/> </returns>
    public async Task<IEnumerable<Models.Lobby>> GetPublicLobbiesAsync(int limit = 50)
    {
        return await lobbyRepository.GetPublicLobbiesAsync(limit);
    }


    public async Task<bool> CreateNewLobbyAsync(LobbyCreationDto dto,Guid creatorId)
    {
        try
        {
            var lobby = new Models.Lobby
            {
                Id = Guid.CreateVersion7(),
                CreatorId = creatorId,
                StartDate = dto.startDate,
                EndDate = dto.endDate,
                Name = dto.name,
                Description = dto.description,
                HasStarted = false,
                IsPublic = dto.isPublic,
                MaxSize = Math.Clamp(dto.size, 2, 16),
            };
            await lobbyRepository.SaveLobbyAsync(lobby);
            return true;
        }
        catch (Exception)
        {
            return false;

        }
    }
}