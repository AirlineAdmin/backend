using System.Globalization;
using NUnit.Framework;

namespace AirlineAdmin.Lobby.API.Tests;


public class LobbyDateTests
{

    [Test]
    public void EnsureLobbyHasEndedReturnsCorrectResponseWhenLobbyCurrentDateIsSameAsEndDate()
    {
        var lobby = new Models.Lobby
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
        
        Assert.That(lobby.HasEnded,Is.EqualTo(true));
    }
}