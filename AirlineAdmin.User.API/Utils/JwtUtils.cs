using System.Security.Claims;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace AirlineAdmin.User.API.Utils;

public static class JwtUtils
{
    public static string GenerateToken(Models.User user)
    {
        var rsa = RsaUtils.LoadRsaKey(Environment.CurrentDirectory + "/rsaPrivateKey");
        
        var signingCredentials = new SigningCredentials(
            new RsaSecurityKey(rsa),
            SecurityAlgorithms.RsaSha256
        );

        if (!int.TryParse(Environment.GetEnvironmentVariable("ACCESS_TOKEN_EXPIRY_MINUTES"), out var expiryTime))
            expiryTime = 15; // If the env variable isn't set, default expiry time is 15 minutes
        
        var tokenHandler = new JsonWebTokenHandler();
        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity([
                new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
                new Claim(JwtRegisteredClaimNames.Name, user.Username),
                new Claim(JwtRegisteredClaimNames.Email, user.Email)
            ]),
            Issuer = Environment.GetEnvironmentVariable("ACCESS_TOKEN_ISSUER"),
            Audience = Environment.GetEnvironmentVariable("ACCESS_TOKEN_AUDIENCE"),
            Expires = DateTime.UtcNow.AddMinutes(expiryTime),
            SigningCredentials = signingCredentials
        };
        
        return tokenHandler.CreateToken(tokenDescriptor);
    }
    
}