using AirlineAdmin.Aircraft.API.DAL;
using AirlineAdmin.Shared.DTOs.Aircraft;
using Microsoft.EntityFrameworkCore;

namespace AirlineAdmin.Aircraft.API.Repositories;

public class AircraftRepository(AircraftDbContext dbContext): IAircraftRepository
{
    public async ValueTask<PublicAircraftDto?> GetAircraftDtoByIcaoAsync(string icao)
    {
        return await dbContext.Aircraft.Where(a => a.Icao == icao).Select(ac =>
            new PublicAircraftDto
            {
                Manufacturer = ac.Manufacturer,
                Family = ac.Family,
                Archetype = ac.Archetype,
                Crew = ac.Crew,
                Dimensions = ac.Dimensions,
                Model = ac.Model,
                PayloadRange = ac.PayloadRange,
                Timeline = ac.Timeline,
                Weight = ac.Weight,
                Icao = ac.Icao,
                Iata = ac.Iata
            }
        ).FirstOrDefaultAsync();
    }

    public async ValueTask<PublicAircraftDto?> GetAircraftDtoByIataAsync(string iata)
    {
        throw new NotImplementedException();
    }

    public async Task SaveAircraft(Models.Aircraft aircraft)
    {
        throw new NotImplementedException();
    }
    
    public async Task SaveAircraftCollection(List<Models.Aircraft> aircraft)
    {
        await dbContext.Aircraft.AddRangeAsync(aircraft);
        
        await dbContext.SaveChangesAsync();
    }
    
}