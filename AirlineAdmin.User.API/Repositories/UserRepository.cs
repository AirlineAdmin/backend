using AirlineAdmin.Shared.DTOs.User;
using AirlineAdmin.User.API.DAL;
using Microsoft.EntityFrameworkCore;

namespace AirlineAdmin.User.API.Repositories;

public class UserRepository(UserDbContext dbContext): IUserRepository
{
    public async Task<UserDto> GetUserDtoByIdAsync(Guid userId)
    {
        throw new NotImplementedException();
    }

    public async Task<Models.User> GetUserByIdAsync(Guid userId)
    {
        return await dbContext.Users.FirstAsync(u => u.Id.Equals(userId));
    }
    
    public async Task<Models.User> GetUserByUsernameAsync(string username)
    {
        return await dbContext.Users.FirstAsync(u => u.Username.Equals(username));
    }

    public async Task<string> GetUserPasswordHashAsync(Guid userId)
    {
        return await dbContext.Users.Select(u => u.PasswordHash).FirstAsync();
    }

    public async Task<bool> UpdateUserInfo(Models.User user)
    {
        throw new NotImplementedException();
    }

    public async Task<bool> DeleteUser(Guid userId)
    {
        throw new NotImplementedException();
    }
}