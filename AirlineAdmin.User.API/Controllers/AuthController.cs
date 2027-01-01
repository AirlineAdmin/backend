using AirlineAdmin.Shared.DTOs.Auth;
using AirlineAdmin.User.API.Extensions;
using AirlineAdmin.User.API.Services;
using AirlineAdmin.User.API.Utils;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;


namespace AirlineAdmin.User.API.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController(UserService userService, RefreshTokenService tokenService): ControllerBase
{
    
    [HttpPost("login")]
    [AllowAnonymous]
    public async Task<IActionResult> Login( [FromBody] LoginRequest loginRequest)
    {
        try
        {
            var user = await userService.GetUserByUsernameAsync(loginRequest.username);
            if (userService.VerifyPasswordMatches(user, loginRequest.password))
            {
                var accessToken = JwtUtils.GenerateToken(user);
                var refreshToken = await tokenService.GenerateAndSaveTokenAsync(user);
        
                HttpContext.SetRefreshTokenCookie(refreshToken.Token);
                HttpContext.SetAccessTokenCookie(accessToken);
                
                return Ok();
            }
        }
        catch (ArgumentException) // TODO, should probably add problem details here
        {
            return BadRequest();  
        }

        return BadRequest();
    }
    
    [HttpPost("signup")]
    [AllowAnonymous]
    public async Task<IActionResult> Signup([FromBody] SignupRequest request)
    {
        try
        {
            var user = await userService.CreateNewUser(request);

            var accessToken = JwtUtils.GenerateToken(user);
            var refreshToken = await tokenService.GenerateAndSaveTokenAsync(user);
        
            HttpContext.SetRefreshTokenCookie(refreshToken.Token);
            HttpContext.SetAccessTokenCookie(accessToken);
            
            return Ok();
        }
        catch (Exception)
        {
            return BadRequest();
        }
    }
    
}