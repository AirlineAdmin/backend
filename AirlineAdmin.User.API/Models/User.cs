using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace AirlineAdmin.User.API.Models;

[PrimaryKey(nameof(Id))]
public class User
{
    public required Guid Id { get; init; }

    [MaxLength(50)]
    public required string Username { get; init; } = string.Empty;
    
    [MaxLength(50)]
    public required string DisplayName { get; init; } = string.Empty;
    
    [MaxLength(255)]
    [EmailAddress]
    public required string Email { get; init; }

    public bool IsEmailConfirmed { get; set; } = false;
    
    public string PasswordHash { get; set; } = string.Empty;
}