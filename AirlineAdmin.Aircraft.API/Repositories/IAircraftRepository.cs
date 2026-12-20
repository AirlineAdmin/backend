using AirlineAdmin.Shared.DTOs.Aircraft;

namespace AirlineAdmin.Aircraft.API.Repositories;

public interface IAircraftRepository
{
    
    /// <summary>
    /// Gets an aircraft by its ICAO asynchronously, returns null if no match was found.
    /// </summary>
    /// <param name="icao">The ICAO code of the aircraft</param>
    /// <returns>A <see cref="ValueTask"/> object, containing the dto of the aircraft on success, null as the value on fail.</returns>
    ValueTask<PublicAircraftDto?> GetAircraftDtoByIcaoAsync(string icao);
    
    
    /// <summary>
    /// Gets an aircraft by its IATA asynchronously, returns null if no match was found.
    /// </summary>
    /// <param name="iata">The IATA code of the aircraft</param>
    /// <returns>A <see cref="ValueTask"/> object, containing the dto of the aircraft on success, null as the value on fail.</returns>
    ValueTask<PublicAircraftDto?> GetAircraftDtoByIataAsync(string iata);
    
    
    /// <summary>
    /// Saves an aircraft to the database
    /// </summary>
    /// <param name="aircraft">The aircraft to save</param>
    /// <returns></returns>
    Task SaveAircraft(Models.Aircraft aircraft);
    
    
    /// <summary>
    /// Saves a collection of aircraft to the database
    /// </summary>
    /// <param name="aircraft">The list of aircraft to save</param>
    /// <returns></returns>
    Task SaveAircraftCollection(List<Models.Aircraft> aircraft);
}