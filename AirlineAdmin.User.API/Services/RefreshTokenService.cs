using System.Security.Cryptography;
using AirlineAdmin.User.API.Models;
using AirlineAdmin.User.API.Repositories;

namespace AirlineAdmin.User.API.Services;

public class RefreshTokenService(IRefreshTokenRepository refreshTokenRepository)
{
    public async Task<RefreshToken> GetRefreshTokenByToken(string token)
    {
        return await refreshTokenRepository.GetRefreshTokenByToken(token);
    }

    public async Task<RefreshToken> GenerateAndSaveTokenAsync(Models.User user)
    {
        var token = new RefreshToken()
        {
            Id = Guid.CreateVersion7(),
            Token = RandomNumberGenerator.GetHexString(32),
            UserId = user.Id,
            ValidTo = DateTime.Now.AddDays(3) // TODO, make this configurable in the env file
        };
        await refreshTokenRepository.SaveRefreshToken(token);
        return token;
    }

    public async Task<bool> DeleteRefreshToken(string token)
    {
        return await refreshTokenRepository.DeleteRefreshToken(token);
    }
}