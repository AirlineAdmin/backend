using System.Text.Json.Serialization;

namespace AirlineAdmin.Shared.DTOs.Aircraft;

public struct Crew
{
    [JsonPropertyName("pilots")]
    public int Pilots { get; init; }
    
    [JsonPropertyName("cabinCrew")]
    public int CabinCrew { get; init; }
}
