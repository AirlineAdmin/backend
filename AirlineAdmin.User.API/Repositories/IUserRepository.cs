using AirlineAdmin.Shared.DTOs.User;


namespace AirlineAdmin.User.API.Repositories;

public interface IUserRepository
{

    /// <summary>
    /// Gets a user DTO by their id, this method is to be used when directly transferring user information from the db to the frontend,
    /// so we can save time and memory by doing a select in the db.
    /// </summary>
    /// <param name="userId">the user's id</param>
    /// <returns><see cref="UserDto"/></returns>
    public Task<UserDto> GetUserDtoByIdAsync(Guid userId);

    
    /// <summary>
    /// Gets a user object by their id, IMPORTANT, this method is only to be used in the service class,
    /// and should never under any circumstances be transferred to the frontend,
    /// see <see cref="GetUserDtoByIdAsync" /> for method appropriate for transferring directly to the frontend.
    /// </summary>
    /// <param name="userId">the user's id</param>
    /// <returns><see cref="Models.User"/></returns>
    public Task<Models.User> GetUserByIdAsync(Guid userId);
    
    /// <summary>
    /// Gets a user object by their username, IMPORTANT, should never under any circumstances be transferred to the frontend,
    /// see <see cref="GetUserDtoByIdAsync" /> for method appropriate for transferring directly to the frontend.
    /// </summary>
    /// <param name="username">the user's username</param>
    /// <returns><see cref="Models.User"/></returns>
    public Task<Models.User> GetUserByUsernameAsync(string username);
    
    /// <summary>
    /// Gets the password hash for comparison in the service class, should NOT under ANY circumstances be transferred to the frontend.
    /// </summary>
    /// <param name="userId">the user's id</param>
    /// <returns>A string containing the Bcrypt-hash of the user's password for comparison in the service layer.</returns>
    public Task<string> GetUserPasswordHashAsync(Guid userId);
    
    /// <summary>
    /// 
    /// </summary>
    /// <param name="user"></param>
    /// <returns></returns>
    public Task<bool> UpdateUserInfoAsync(Models.User user); // TODO, need to find more efficient way of doing updates.


    /// <summary>
    /// Saves a new user to the db
    /// </summary>
    /// <param name="user">the new user to create</param>
    /// <returns>a <see cref="bool"/> on completion indicating success or not</returns>
    public Task<bool> SaveUserAsync(Models.User user);
    
    /// <summary>
    /// 
    /// </summary>
    /// <param name="userId"></param>
    /// <returns></returns>
    public Task<bool> DeleteUserAsync(Guid userId);

}