using EduHub.Ch02.Domain;

namespace EduHub.Ch02.Abstractions;

// ISP: tách đọc và ghi
public interface IClubReader { Club? GetById(Guid id); }
public interface IClubRepository : IClubReader { void Add(Club club); }

// Factory + DIP
public interface INotifier { void Send(string to, string message); }

// Observer
public interface IEventObserver { void OnEventCreated(Event ev, Club club); }

// Strategy
public interface IReportStrategy { string Render(IReadOnlyList<Event> events); }
