namespace AirlineAdmin.Lobby.API.Repositories;

public interface ILobbyRepository
{
    
    /// <summary>
    /// Gets a lobby by its id
    /// </summary>
    /// <param name="id">the lobby's id</param>
    /// <returns><see cref="Models.Lobby"/></returns>
    public Task<Models.Lobby> GetLobbyById(Guid id);

    /// <summary>
    /// Searches for lobbies by their name
    /// </summary>
    /// <param name="prefix"></param>
    /// <returns></returns>
    public Task<Models.Lobby> SearchForLobbyByName(string prefix);

    /// <summary>
    /// Gets 50 (by default) public lobbies.
    /// </summary>
    /// <returns>An <see cref="IEnumerable{T}"/> of public <see cref="Models.Lobby"/> </returns>
    public Task<IEnumerable<Models.Lobby>> GetPublicLobbies(int limit = 50);
    
    /// <summary>
    /// 
    /// </summary>
    /// <param name="lobbyId"></param>
    /// <param name="airlineId"></param>
    /// <returns></returns>
    public Task<bool> AddAirlineToLobby(Guid lobbyId, Guid airlineId);

    /// <summary>
    /// 
    /// </summary>
    /// <param name="newTime"></param>
    /// <returns></returns>
    public Task<bool> UpdateLobbyTime(DateOnly newTime);

    /// <summary>
    /// 
    /// </summary>
    /// <param name="lobby"></param>
    /// <returns></returns>
    public Task<bool> SaveLobby(Models.Lobby lobby);
    
    
    /// <summary>
    /// 
    /// </summary>
    /// <param name="lobbyId"></param>
    /// <returns></returns>
    public Task<bool> DeleteLobby(Guid lobbyId);
}