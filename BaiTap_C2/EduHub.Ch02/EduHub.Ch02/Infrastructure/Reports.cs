using EduHub.Ch02.Abstractions;
using EduHub.Ch02.Domain;

namespace EduHub.Ch02.Infrastructure;

public class TextReport : IReportStrategy
{
    public string Render(IReadOnlyList<Event> events) => string.Join(Environment.NewLine,
        events.Select(e => $"{e.Title}: {e.Registrations.Count}/{e.Capacity} đăng ký"));
}

public class CsvReport : IReportStrategy
{
    public string Render(IReadOnlyList<Event> events) => string.Join(Environment.NewLine,
        events.Select(e => $"\"{e.Title.Replace("\"", "\"\"")}\",{e.Registrations.Count},{e.Capacity}")
              .Prepend("Title,Registered,Capacity"));
}
