using AirlineAdmin.Shared.DTOs.User;


namespace AirlineAdmin.User.API.Repositories;

public interface IUserRepository
{

    public Task<UserDto> GetUserDtoByIdAsync(Guid userId);

    public Task<Models.User> GetUserByIdAsync(Guid userId);

    public Task<bool> ValidateUserPassword(Guid userId, string passwordToMatch);

    public Task<bool> UpdateUserInfo(Models.User user); // TODO, need to find better way of doing updates.

    public Task<bool> DeleteUser(Guid userId);

}