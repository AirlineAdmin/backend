using AirlineAdmin.User.API.Models;

namespace AirlineAdmin.User.API.Repositories;

public interface IRefreshTokenRepository
{
    public Task<RefreshToken> GetRefreshTokenByToken(string token);

    public Task<bool> SaveRefreshToken(RefreshToken token);
    
    public Task<bool> DeleteRefreshToken(string token);
}