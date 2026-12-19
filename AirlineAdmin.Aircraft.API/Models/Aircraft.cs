using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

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
    
    [JsonPropertyName("internal")]
    public InternalDimensions Internal { get; set; }
}

public struct Weight
{
    [JsonPropertyName("mtow")]
    public int MTow { get; init; }
    
    [JsonPropertyName("oew")]
    public int Oew { get; init; }
    
    [JsonPropertyName("maxZeroFuelWeight")]
    public int MaxZeroFuelWeight { get; init; }
    
    [JsonPropertyName("fuelCapacity")]
    public int FuelCapacity { get; init; }
}

public struct PayloadRange
{
    public struct PayloadCoordinate
    {
        [JsonPropertyName("weight")]
        public int Weight { get; init; }
        
        [JsonPropertyName("range")]
        public int Range { get; init; }
    }
    
    
    [JsonPropertyName("b")]
    public PayloadCoordinate B { get; set; }
    
    [JsonPropertyName("c")]
    public PayloadCoordinate C { get; set; }
    
    [JsonPropertyName("d")]
    public PayloadCoordinate D { get; set; }
}

public struct Crew
{
    [JsonPropertyName("pilots")]
    public int Pilots { get; init; }
    
    [JsonPropertyName("cabinCrew")]
    public int CabinCrew { get; init; }
}
