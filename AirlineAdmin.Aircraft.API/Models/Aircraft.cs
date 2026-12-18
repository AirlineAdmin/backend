using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace AirlineAdmin.Aircraft.API.Models;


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
    
    [JsonPropertyName("firstFlight")]
    public DateOnly FirstFlight { get; set; }
}

public struct Dimensions
{
    public struct ExternalDimensions
    {
        [JsonPropertyName("width")]
        public int Width { get; init; }
        
        [JsonPropertyName("length")]
        public int Length { get; init; }
        
        [JsonPropertyName("height")]
        public int Height { get; init; }
        
        [JsonPropertyName("wingspan")]
        public int Wingspan { get; init; }
    }

    public struct InternalDimensions
    {
        [JsonPropertyName("cabinWidth")]
        public int Width { get; init; }
        
        [JsonPropertyName("cabinHeight")]
        public int Height { get; init; }
        
        [JsonPropertyName("cabinLength")]
        public int Length { get; init; }
        
        [JsonPropertyName("lowerCargoHold")]
        public int LowerCargoHold { get; init; }
    }
    
    [JsonPropertyName("external")]
    public ExternalDimensions External { get; set; }
    
    
    [JsonPropertyName("certification")]
    public DateOnly Certification { get; set; }
}

public struct Weight
{
    [JsonPropertyName("mtow")]
    public int MTOW { get; init; }
    
    [JsonPropertyName("oew")]
    public int OEW { get; init; }
}