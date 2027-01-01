using AirlineAdmin.User.API.DAL;
using AirlineAdmin.User.API.Models;
using Microsoft.EntityFrameworkCore;

namespace AirlineAdmin.User.API.Repositories;

public class RefreshTokenRepository(UserDbContext dbContext): IRefreshTokenRepository
{
    public async Task<RefreshToken> GetRefreshTokenByToken(string token)
    {
        return await dbContext.RefreshTokens.FirstAsync(rt => rt.Token.Equals(token));
    }


    public async Task<bool> SaveRefreshToken(RefreshToken token)
    {
        try
        {
            dbContext.RefreshTokens.Add(token);
            await dbContext.SaveChangesAsync();
            return true;
        }
        catch (Exception)
        {
            return false; // TODO, make error handling more specific and robust.
        }
        
    }

    public async Task<bool> DeleteRefreshToken(string token)
    {
        try
        {
            RefreshToken tokenToDelete = await dbContext.RefreshTokens.FirstAsync(rt => rt.Token.Equals(token));
            dbContext.RefreshTokens.Remove(tokenToDelete);
            await dbContext.SaveChangesAsync();
            return true;
        }
        catch (InvalidOperationException)
        {
            return false;
        }
    }
}