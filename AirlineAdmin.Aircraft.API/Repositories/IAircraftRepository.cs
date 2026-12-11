using AirlineAdmin.Shared.DTOs.Aircraft;

namespace AirlineAdmin.Aircraft.API.Repositories;

public interface IAircraftRepository
{
    ValueTask<PublicAircraftDto> GetAircraftDtoByIcaoAsync(string icao);
    ValueTask<PublicAircraftDto> GetAircraftDtoByIataAsync(string iata);
    
    Task SaveAircraft(Models.Aircraft aircraft);
}