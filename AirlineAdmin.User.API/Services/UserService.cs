using AirlineAdmin.User.API.Repositories;

namespace AirlineAdmin.User.API.Services;

public class UserService(IUserRepository userRepository)
{

    public async Task<Models.User> GetUserByUsernameAsync(string username)
    {
        return await userRepository.GetUserByUsernameAsync(username);
    }
}