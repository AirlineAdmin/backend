using System.ComponentModel.DataAnnotations;
using AirlineAdmin.Shared.Extensions;
using AirlineAdmin.User.API.Extensions;
using Microsoft.EntityFrameworkCore;

namespace AirlineAdmin.User.API.Models;

[PrimaryKey(nameof(Id))]
public class RefreshToken
{
    public required Guid Id { get; init; }
    
    [MaxLength(32)]
    public required string Token { get; init; }

    public required DateTime ValidTo { get; init; }
    
    public required Guid UserId { get; init; }
    
    /// <summary>
    /// As guid v7s contain their creation time (in UTC!!), we can use that as the valid from time. 
    /// </summary>
    /// <returns>A <see cref="DateTime"/> object containing the date the refresh token was created</returns>
    public DateTime ValidFrom()
    {
        return Id.GetDateTimeFromV7();
    }
}