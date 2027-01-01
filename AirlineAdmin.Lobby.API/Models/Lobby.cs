using System.ComponentModel.DataAnnotations;
using AirlineAdmin.Shared.DTOs.Lobby;
using AirlineAdmin.Shared.Extensions;
using Microsoft.EntityFrameworkCore;

namespace AirlineAdmin.Lobby.API.Models;

[PrimaryKey(nameof(Id))]
public class Lobby
{
    public required Guid Id { get; init; }
    
    public required Guid CreatorId { get; init; }
    
    [MaxLength(50)]
    public required string Name { get; init; }
    
    public required bool IsPublic { get; set; }
    
    [MaxLength(255)]
    public string? Description { get; init; }
    
    public required int MaxSize { get; set; } = 16;
    public IEnumerable<Guid>? Airlines { get; set; } // Thinking behind this is for the user's browser to query the airline microservice for details
    
    public required DateOnly StartDate { get; init; }
    
    public required bool HasStarted { get; init; }
    public DateOnly CurrentDate { get; set; }
    
    public required DateOnly EndDate { get; init; }
    
    // public EconomySettings? EconomySettings { get; set; } // Not functional yet, but I want it to be a part of the schema to have a reference point later on


    /// <summary>
    /// Simple utility to get when a lobby was created, always returned as UTC!
    /// </summary>
    /// <returns></returns>
    public DateTime Created()
    {
        return Id.GetDateTimeFromV7();
    }

    /// <summary>
    /// Simple method to check if a lobby has ended.
    /// </summary>
    /// <returns></returns>
    public bool HasEnded()
    {
        return CurrentDate.CompareTo(EndDate) >= 0;
    }
}