using AirlineAdmin.Shared.DTOs.Auth;
using AirlineAdmin.User.API.Repositories;

namespace AirlineAdmin.User.API.Services;

public class UserService(IUserRepository userRepository)
{

    public async Task<Models.User> GetUserByUsernameAsync(string username)
    {
        return await userRepository.GetUserByUsernameAsync(username);
    }

    public bool VerifyPasswordMatches(Models.User user, string password)
    {
        return BCrypt.Net.BCrypt.EnhancedVerify(password, user.PasswordHash);
    }


    public async Task<Models.User> CreateNewUser(SignupRequest signupRequest)
    {
        var user = new Models.User
        {
            Id = Guid.CreateVersion7(),
            Username = signupRequest.username,
            DisplayName = signupRequest.username, // At signup, this becomes the same, but users can change this later.
            Email = signupRequest.email,
            IsEmailConfirmed = false,
            PasswordHash = BCrypt.Net.BCrypt.EnhancedHashPassword(signupRequest.password)
        };
        await userRepository.SaveUserAsync(user);
        return user;
    }
}