using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AirlineAdmin.Finance.API.Controllers;

[ApiController]
[Authorize]
public class TransactionController: ControllerBase
{
    
}