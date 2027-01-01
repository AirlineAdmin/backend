using System.Globalization;
using NUnit.Framework;

namespace AirlineAdmin.Lobby.API.Tests;


public class LobbyDateTests
{
    
    private Models.Lobby _lobby = new()
    {
        Id = Guid.CreateVersion7(),
        CreatorId = Guid.CreateVersion7(),
        StartDate = DateOnly.Parse("2026-10-10", CultureInfo.InvariantCulture),
        EndDate = DateOnly.Parse("2026-10-10", CultureInfo.InvariantCulture),
        CurrentDate = DateOnly.Parse("2026-10-10", CultureInfo.InvariantCulture),
        Name = "test",
        Description = "test",
        HasStarted = true,
        IsPublic = true,
        MaxSize = 1,
    };

    [Test]
    public void EnsureLobbyHasEndedReturnsCorrectResponseWhenLobbyCurrentDateIsSameAsEndDate()
    {
        Assert.That(_lobby.HasEnded,Is.EqualTo(true));
    }
    
    [Test]
    public void EnsureLobbyCreationDateTimeHasCorrectYearAndDate()
    {
        DateTime created = _lobby.Created();
        
        Assert.That(created.ToShortDateString(),Is.EqualTo(DateTime.UtcNow.ToShortDateString()));
    }
    
    [Test]
    public void EnsureLobbyCreationDateTimeHasCorrectHourAndMinutes()
    {
        DateTime created = _lobby.Created();
        
        Assert.That(created.ToShortTimeString(),Is.EqualTo(DateTime.UtcNow.ToShortTimeString()));
    }
}