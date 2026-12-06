using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using AirlineAdmin.Aircraft.API.Enums;

namespace AirlineAdmin.Aircraft.API.Models;


public sealed class Aircraft
{
    public Guid Id { get; init; }
    
    [JsonPropertyName("manufacturer")]
    [MaxLength(100)]
    public required string Manufacturer { get; init; }
    
    [JsonPropertyName("aircraftFamily")]
    [MaxLength(15)]
    public string? Family { get; init; }
    
    [JsonPropertyName("aircraftModel")]
    [MaxLength(50)]
    public required string Model { get; init; }
    
    [JsonPropertyName("aircraftIcao")]
    [MaxLength(4)]
    public required string Icao { get; init; }
    
    [JsonPropertyName("aircraftArchetype")]
    public required AircraftArchetype Archetype { get; set; }
    
    [JsonPropertyName("timeline")]
    public required Timeline Timeline { get; init; }
}


/// <summary>
/// Although these are defined here, they are going to have some wiggle room in actual lobbies, how do I do that, no clue.
/// </summary>
public struct Timeline
{
    [JsonPropertyName("productionStart")]
    public DateOnly ProductionStart { get; set; }
    
    [JsonPropertyName("certification")]
    public DateOnly Certification { get; set; }
}