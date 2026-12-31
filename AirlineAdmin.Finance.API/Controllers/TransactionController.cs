using AirlineAdmin.Finance.API.Services;
using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AirlineAdmin.Finance.API.Controllers;

[ApiController]
[ApiVersion("1")]
[Route("api/v{version:apiVersion}/transaction")] 
public class TransactionController(TransactionService transactionService): ControllerBase
{
    
    [HttpGet("detail")]
    public async Task<IActionResult> GetTransactionDetails()
    {
        return Ok();
    }
    
    [HttpGet("airline/{guid}")]
    public async Task<IActionResult> GetTransactionsForAirline([FromRoute] string guid,[FromQuery] int limit = 50)
    {
        if (Guid.TryParse(guid, out var validGuid))
        {
            var transactions = await transactionService.GetTransactionsByAirlineIdAsync(validGuid,limit);
            return Ok(transactions);
        }
        return Problem(type: "Bad request",title: "Invalid GUID.",statusCode: StatusCodes.Status400BadRequest);
    }
}