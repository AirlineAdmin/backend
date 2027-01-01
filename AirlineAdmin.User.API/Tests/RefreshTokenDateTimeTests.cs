using System.Security.Cryptography;
using AirlineAdmin.User.API.Models;
using NUnit.Framework;

namespace AirlineAdmin.User.API.Tests;

public class RefreshTokenDateTimeTests
{
    private RefreshToken _token = new()
    {
        Id = Guid.CreateVersion7(),
        Token = RandomNumberGenerator.GetHexString(32),
        UserId = Guid.CreateVersion7(),
        ValidTo = DateTime.Now.AddDays(3)
    };
    
    [Test]
    public void EnsureTokenValidFromDateTimeHasCorrectYearAndDate()
    {
        DateTime created = _token.ValidFrom();
        
        Assert.That(created.ToShortDateString(),Is.EqualTo(DateTime.UtcNow.ToShortDateString()));
    }
    
    [Test]
    public void EnsureTokenValidFromDateTimeHasCorrectHourAndMinutes()
    {
        DateTime created = _token.ValidFrom();
        
        Assert.That(created.ToShortTimeString(),Is.EqualTo(DateTime.UtcNow.ToShortTimeString()));
    }
}