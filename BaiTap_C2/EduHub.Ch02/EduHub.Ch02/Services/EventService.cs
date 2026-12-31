using EduHub.Ch02.Abstractions;
using EduHub.Ch02.Domain;

namespace EduHub.Ch02.Services;

/// <summary>SRP: chỉ điều phối nghiệp vụ sự kiện; phụ thuộc vào interface (DIP).</summary>
public class EventService(IClubReader clubs, IEnumerable<IEventObserver> observers)
{
    private readonly List<Event> _events = new();
    public IReadOnlyList<Event> Events => _events;

    public Event CreateEvent(Guid clubId, string title, DateTime date, int capacity, bool isOnline)
    {
        var club = clubs.GetById(clubId)
            ?? throw new InvalidOperationException("Không tìm thấy CLB.");
        var ev = Event.Create(clubId, title, date, capacity, isOnline);
        _events.Add(ev);
        foreach (var o in observers) o.OnEventCreated(ev, club);
        return ev;
    }
}
