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


    /// <summary>
    /// Creates a new lobby with the given values sent from the frontend
    /// </summary>
    /// <param name="dto">the dto sent from the frontend</param>
    /// <param name="creatorId">the id of the one sending the request, acquired from HttpContext NameId claim</param>
    /// <returns>a <see cref="bool"/> indicating successful creation or not.</returns>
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
    
    
    /// <summary>
    /// Deletes a lobby with the given id as long as the one requesting the deletion is the same as the owner.
    /// </summary>
    /// <param name="id">The id of the lobby</param>
    /// <param name="requestorId">the id of the one requesting the deletion</param>
    /// <returns>A <see cref="bool"/> representing the success or not</returns>
    public async Task<bool> DeleteLobbyByIdAsync(Guid id,Guid requestorId)
    {
        var lobby = await lobbyRepository.GetLobbyByIdAsync(id);
        if (lobby.CreatorId.Equals(requestorId))
        {
            await lobbyRepository.DeleteLobbyAsync(lobby.Id);
            return true;
        }
        return false;
    }
}