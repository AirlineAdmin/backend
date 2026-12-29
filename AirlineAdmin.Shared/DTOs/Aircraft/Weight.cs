using System.Text.Json.Serialization;

namespace AirlineAdmin.Shared.DTOs.Aircraft;

public struct Weight
{
    [JsonPropertyName("mtow")]
    public double MTow { get; init; }
    
    [JsonPropertyName("oew")]
    public double Oew { get; init; }
    
    [JsonPropertyName("maxZeroFuelWeight")]
    public double MaxZeroFuelWeight { get; init; }
    
    [JsonPropertyName("fuelCapacity")]
    public double FuelCapacity { get; init; }
}