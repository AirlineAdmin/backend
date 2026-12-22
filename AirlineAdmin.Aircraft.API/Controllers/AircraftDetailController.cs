using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AirlineAdmin.Aircraft.API.Controllers;

[ApiController]
[Authorize]
[Route("api/v{version}/aircraft")]
public class AircraftDetailController: ControllerBase
{
    
    [HttpGet("{icao}/details")]
    public IActionResult GetAircraftDetails(string icao)
    {
        
        
        return Ok(new List<Models.Aircraft>());
    }

    [HttpGet("{icao}/image")]
    public IActionResult GetAircraftImage(string icao)
    {
        return Ok(new FileStream("", FileMode.Open));
    }
}