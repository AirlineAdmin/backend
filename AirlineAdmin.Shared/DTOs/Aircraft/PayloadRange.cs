using System.Text.Json.Serialization;

namespace AirlineAdmin.Shared.DTOs.Aircraft;

public struct PayloadRange
{
    
    [JsonPropertyName("b")]
    public double B { get; set; }
    
    [JsonPropertyName("c")]
    public double C { get; set; }
    
    [JsonPropertyName("d")]
    public double D { get; set; }
}
