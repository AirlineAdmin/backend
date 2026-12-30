using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AirlineAdmin.Finance.API.Controllers;

[ApiController]
[Authorize]
[ApiVersion("1")]
[Route("api/v{version:apiVersion}/transaction")] 
public class TransactionController: ControllerBase
{
    
    [HttpGet("detail")]
    public async Task<IActionResult> GetTransactionDetails()
    {
        return Ok();
    }
}