using AirlineAdmin.Shared.DTOs.Aircraft;

namespace AirlineAdmin.Aircraft.API.Repositories;

public class AircraftRepository: IAircraftRepository
{
    public async ValueTask<PublicAircraftDto> GetAircraftDtoByIcaoAsync(string icao)
    {
        throw new NotImplementedException();
    }

    public async ValueTask<PublicAircraftDto> GetAircraftDtoByIataAsync(string iata)
    {
        throw new NotImplementedException();
    }

    public async Task SaveAircraft(Models.Aircraft aircraft)
    {
        throw new NotImplementedException();
    }
}