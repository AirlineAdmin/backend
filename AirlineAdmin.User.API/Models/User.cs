using System.ComponentModel.DataAnnotations;

namespace AirlineAdmin.User.API.Models;

public class User
{
    public required Guid Id { get; set; } = Guid.CreateVersion7();

    public required string Username { get; init; } = string.Empty;
    
    [MaxLength(50)]
    public required string DisplayName { get; set; } = string.Empty;
}