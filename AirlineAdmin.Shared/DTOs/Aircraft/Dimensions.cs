using System.Text.Json.Serialization;

namespace AirlineAdmin.Shared.DTOs.Aircraft;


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
