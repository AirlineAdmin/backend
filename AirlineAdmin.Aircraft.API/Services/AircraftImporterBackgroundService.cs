using System.Text.Json;
using AirlineAdmin.Aircraft.API.Repositories;

namespace AirlineAdmin.Aircraft.API.Services;

public class AircraftImporterBackgroundService(IServiceProvider services): BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var files = Directory.GetFiles("Resources/Aircraft/","*.json",SearchOption.AllDirectories)
            .Where(p => !p.Contains("schema.json")); // Exclude the schema file

        var aircraftToSave = new List<Models.Aircraft>();
        
        foreach (var fileName in files)
        {
            var file = new FileStream(fileName, FileMode.Open);

            try
            {
                var aircraft = await JsonSerializer.DeserializeAsync<Models.Aircraft>(file,cancellationToken: stoppingToken);
                if(aircraft != null)
                    aircraftToSave.Add(aircraft);
            }
            catch (JsonException e)
            {
                Console.WriteLine("Something happened during json parsing: " + e.Message);
            }
            
        }

        await using var scope = services.CreateAsyncScope();
        var aircraftRepository = scope.ServiceProvider.GetRequiredService<IAircraftRepository>();
            
        await aircraftRepository.SaveAircraftCollection(aircraftToSave);
    }
}