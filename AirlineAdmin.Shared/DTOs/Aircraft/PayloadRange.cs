using System.Text.Json.Serialization;

namespace AirlineAdmin.Shared.DTOs.Aircraft;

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
