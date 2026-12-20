using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace AirlineAdmin.Shared.DTOs.Aircraft;

public class PublicAircraftDto
{
    [JsonPropertyName("manufacturer")]
    [MaxLength(100)]
    public required string Manufacturer { get; init; }
    
    [JsonPropertyName("aircraftFamily")]
    public string? Family { get; init; }
    
    [JsonPropertyName("aircraftModel")]
    public required string Model { get; init; }
    
    [JsonPropertyName("aircraftIcao")]
    public string? Icao { get; init; }
    
    [JsonPropertyName("aircraftIata")]
    public string? Iata { get; init; }
    
    [JsonPropertyName("aircraftArchetype")]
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