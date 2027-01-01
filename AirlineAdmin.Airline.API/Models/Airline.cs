using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace AirlineAdmin.Airline.API.Models;

[PrimaryKey(nameof(Id))]
public class Airline
{
    public required Guid Id { get; init; }
    
    [MaxLength(50)]
    public required string Name { get; init; }
    [MaxLength(2)]
    public required string Shorthand { get; init; }
    
    public required Guid UserId { get; init; }
    
}