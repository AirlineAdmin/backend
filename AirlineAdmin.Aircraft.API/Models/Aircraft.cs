using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using AirlineAdmin.Shared.DTOs.Aircraft;

namespace AirlineAdmin.Aircraft.API.Models;


/// <summary>
/// See schema at <see href="https://airlineadmin.com/aircraft.schema.json">Aircraft Schema</see>
/// 
/// </summary>
public sealed class Aircraft
{
    public Guid Id { get; init; } = Guid.CreateVersion7();
    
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
    public string? Icao { get; init; }
    
    [JsonPropertyName("aircraftIata")]
    [MaxLength(3)]
    public string? Iata { get; init; }
    
    [JsonPropertyName("aircraftArchetype")]
    [MaxLength(25)]
    public required string Archetype { get; init; }
    
    [JsonPropertyName("timeline")]
    public required Timeline Timeline { get; init; }
    
    [JsonPropertyName("dimensions")]
    public required Dimensions Dimensions { get; init; }
    
    [JsonPropertyName("weight")]
    public required Weight Weight { get; init; }
    
    [JsonPropertyName("payloadRange")]
    public required PayloadRange PayloadRange { get; init; }
    
    [JsonPropertyName("crew")]
    public required Crew Crew { get; init; }
}

