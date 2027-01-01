namespace AirlineAdmin.Lobby.API.Repositories;

public interface ILobbyRepository
{
    
    /// <summary>
    /// Gets a lobby by its id
    /// </summary>
    /// <param name="id">the lobby's id</param>
    /// <returns><see cref="Models.Lobby"/></returns>
    public Task<Models.Lobby> GetLobbyByIdAsync(Guid id);

    /// <summary>
    /// Searches for lobbies by their name
    /// </summary>
    /// <param name="prefix"></param>
    /// <returns></returns>
    public Task<Models.Lobby> SearchForLobbyByNameAsync(string prefix);

    /// <summary>
    /// Gets 50 (by default) public lobbies, ordered descending by creation time. 
    /// </summary>
    /// <returns>An <see cref="IEnumerable{T}"/> of public <see cref="Models.Lobby"/> </returns>
    public Task<IEnumerable<Models.Lobby>> GetPublicLobbiesAsync(int limit = 50);
    
    /// <summary>
    /// Adds an airline by its id to the specified lobby
    /// </summary>
    /// <param name="lobbyId"></param>
    /// <param name="airlineId"></param>
    /// <returns></returns>
    public Task<bool> AddAirlineToLobbyAsync(Guid lobbyId, Guid airlineId);

    /// <summary>
    /// Updates the time of the specified lobby
    /// </summary>
    /// <param name="lobbyId">The id of the lobby to update</param>
    /// <param name="newTime">the new time to update to</param>
    /// <returns>A <see cref="bool"/> representing success or not</returns>
    public Task<bool> UpdateLobbyTimeAsync(Guid lobbyId, DateOnly newTime);

    /// <summary>
    /// Saves a lobby to the db
    /// </summary>
    /// <param name="lobby">the populated lobby entity</param>
    /// <returns><see cref="bool"/> indicating the lobby got successfully saved or not</returns>
    public Task<bool> SaveLobbyAsync(Models.Lobby lobby);
    
    
    /// <summary>
    /// Deletes a lobby from the db, returns false if the lobby does not exist.
    /// </summary>
    /// <param name="lobbyId">the id of the lobby</param>
    /// <returns><see cref="bool"/> indicating a successful deletion or not</returns>
    public Task<bool> DeleteLobbyAsync(Guid lobbyId);
}