using System.Text.Json.Serialization;

namespace AirlineAdmin.Shared.DTOs.Aircraft;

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