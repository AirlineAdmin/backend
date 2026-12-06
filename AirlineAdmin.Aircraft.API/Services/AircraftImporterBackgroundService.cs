using System.Text.Json;

namespace AirlineAdmin.Aircraft.API.Services;

public class AircraftImporterBackgroundService: BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var files = Directory.GetFiles("Resources/Aircraft/","*.json",SearchOption.AllDirectories)
            .Where(p => !p.Contains("schema.json")); // Exclude the schema file
        
        
        foreach (var fileName in files)
        {
            var file = await File.ReadAllTextAsync(fileName,stoppingToken);
            var aircraft = JsonSerializer.Deserialize<Models.Aircraft>(file);
        }
    }
}