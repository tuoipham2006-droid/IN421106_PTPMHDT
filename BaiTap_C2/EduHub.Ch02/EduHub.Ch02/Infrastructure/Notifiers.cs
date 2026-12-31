using EduHub.Ch02.Abstractions;
using EduHub.Ch02.Domain;

namespace EduHub.Ch02.Infrastructure;

public enum Channel { Email, Sms }

public class EmailNotifier : INotifier
{
    public void Send(string to, string message) => Console.WriteLine($"[Email] {to}: {message}");
}

public class SmsNotifier : INotifier
{
    public void Send(string to, string message) => Console.WriteLine($"[SMS] {to}: {message}");
}

/// <summary>Factory tạo kênh thông báo.</summary>
public static class NotifierFactory
{
    public static INotifier Create(Channel channel) => channel switch
    {
        Channel.Email => new EmailNotifier(),
        Channel.Sms => new SmsNotifier(),
        _ => throw new ArgumentOutOfRangeException(nameof(channel))
    };
}

/// <summary>Observer: báo cho thành viên khi CLB có sự kiện mới.</summary>
public class MemberObserver(INotifier notifier) : IEventObserver
{
    public void OnEventCreated(Event ev, Club club)
    {
        foreach (var m in club.Members)
            notifier.Send(m.Email, $"{club.Name} có sự kiện mới: {ev.Title}");
    }
}
