using System.IdentityModel.Tokens.Jwt;
using AirlineAdmin.Lobby.API.Services;
using AirlineAdmin.Shared.DTOs.Lobby;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AirlineAdmin.Lobby.API.Controllers;

[ApiController]
[Authorize]
[Route("api/lobby")]
public class LobbyController(LobbyService lobbyService):ControllerBase
{


    [HttpGet("{id}/details")]
    public async Task<IActionResult> GetLobbyDetails([FromRoute] string id)
    {
        if (Guid.TryParse(id, out Guid resId))
        {
            var lobby = await lobbyService.GetLobbyByIdAsync(resId);
            return Ok(lobby);
        }

        return BadRequest();
    }
    
    [HttpGet("public")]
    public async Task<IActionResult> GetPublicLobbies([FromQuery] int? limit)
    {
        return Ok(await lobbyService.GetPublicLobbiesAsync(limit ?? 50));
    }
    

    [HttpPost("new")]
    public async Task<IActionResult> CreateNewLobby([FromBody] LobbyCreationDto dto)
    {
        var creatorId = HttpContext.User.Claims.First(c => c.Type == JwtRegisteredClaimNames.NameId);
        
        if (!Guid.TryParse(creatorId.Value, out Guid resId)) return BadRequest();
        
        if (await lobbyService.CreateNewLobbyAsync(dto, resId)) return Ok();
        
        return BadRequest();
        
    }
    
    [HttpPost("{id}/delete")]
    public async Task<IActionResult> DeleteLobby([FromRoute] string id)
    {
        var creatorId = HttpContext.User.Claims.First(c => c.Type == JwtRegisteredClaimNames.NameId);
        
        if (!Guid.TryParse(creatorId.Value, out Guid creId) || 
            !Guid.TryParse(id, out Guid lobId)) 
            return BadRequest();
        
        if (await lobbyService.DeleteLobbyByIdAsync(lobId,creId)) return Ok();
        
        return BadRequest();
        
    }
    
}