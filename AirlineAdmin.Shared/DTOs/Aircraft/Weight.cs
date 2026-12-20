using System.Text.Json.Serialization;

namespace AirlineAdmin.Shared.DTOs.Aircraft;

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