using EduHub.Ch02.Domain;
using Xunit;

namespace EduHub.Ch02.Tests;

public class DomainTests
{
    private static Member NewMember(string code = "SV001") => Member.Create("An", "an@example.com", code);
    private static Event NewEvent(int capacity = 1) =>
        Event.Create(Guid.NewGuid(), "Workshop", DateTime.Now.AddDays(1), capacity, false);

    [Fact]
    public void AddMember_Duplicate_Throws()
    {
        // Arrange
        var club = Club.Create("Tech", "CNTT");
        club.AddMember(NewMember());
        // Act & Assert
        Assert.Throws<InvalidOperationException>(() => club.AddMember(NewMember()));
    }

    [Fact]
    public void Register_WhenFull_Throws()
    {
        var ev = NewEvent();
        ev.Register(NewMember());
        Assert.Throws<InvalidOperationException>(() => ev.Register(NewMember("SV002")));
    }

    [Fact]
    public void CheckIn_WhenPending_Throws()
    {
        var registration = NewEvent().Register(NewMember());
        Assert.Throws<InvalidOperationException>(() => registration.DoCheckIn("Manual"));
    }
}
