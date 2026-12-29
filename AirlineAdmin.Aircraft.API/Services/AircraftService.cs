using AirlineAdmin.Aircraft.API.Repositories;
using AirlineAdmin.Shared.DTOs.Aircraft;

namespace AirlineAdmin.Aircraft.API.Services;

public class AircraftService(IAircraftRepository aircraftRepository)
{
    public async Task<PublicAircraftDto> GetAircraftByIcao(string icao)
    {
        return await aircraftRepository.GetAircraftDtoByIcaoAsync(icao);
    }
}