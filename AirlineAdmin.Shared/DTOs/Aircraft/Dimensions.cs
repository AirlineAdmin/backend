using System.Text.Json.Serialization;

namespace AirlineAdmin.Shared.DTOs.Aircraft;


public struct Dimensions
{
    public struct ExternalDimensions
    {
        [JsonPropertyName("width")]
        public double Width { get; init; }
        
        [JsonPropertyName("length")]
        public double Length { get; init; }
        
        [JsonPropertyName("height")]
        public double Height { get; init; }
        
        [JsonPropertyName("wingspan")]
        public double Wingspan { get; init; }
    }

    public struct InternalDimensions
    {
        [JsonPropertyName("cabinWidth")]
        public double Width { get; init; }
        
        [JsonPropertyName("cabinHeight")]
        public double Height { get; init; }
        
        [JsonPropertyName("cabinLength")]
        public double Length { get; init; }
        
        [JsonPropertyName("lowerCargoHold")]
        public double LowerCargoHold { get; init; }
    }
    
    [JsonPropertyName("external")]
    public ExternalDimensions External { get; set; }
    
    [JsonPropertyName("internal")]
    public InternalDimensions Internal { get; set; }
}
