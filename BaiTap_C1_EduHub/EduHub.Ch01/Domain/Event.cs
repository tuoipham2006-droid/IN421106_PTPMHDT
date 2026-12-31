namespace EduHub.Ch01.Domain;

/// <summary>Sự kiện do CLB tổ chức; quản lý danh sách đăng ký.</summary>
public class Event
{
    private readonly List<Registration> _registrations = new();

    public Guid Id { get; } = Guid.NewGuid();
    public Guid ClubId { get; }
    public string Title { get; }
    public DateTime Date { get; }
    public int Capacity { get; }
    public bool IsOnline { get; }
    public IReadOnlyList<Registration> Registrations => _registrations;

    private Event(Guid clubId, string title, DateTime date, int capacity, bool isOnline) =>
        (ClubId, Title, Date, Capacity, IsOnline) = (clubId, title, date, capacity, isOnline);

    public static Event Create(Guid clubId, string title, DateTime date, int capacity, bool isOnline)
    {
        if (clubId == Guid.Empty || string.IsNullOrWhiteSpace(title))
            throw new ArgumentException("CLB và tiêu đề sự kiện không hợp lệ.");
        if (capacity <= 0)
            throw new ArgumentException("Sức chứa phải lớn hơn 0.");
        return new Event(clubId, title.Trim(), date, capacity, isOnline);
    }

    public Registration Register(Member member)
    {
        var active = _registrations.Where(r => r.Status != RegistrationStatus.Cancelled).ToList();
        if (active.Any(r => r.MemberId == member.Id))
            throw new InvalidOperationException("Sinh viên đã đăng ký sự kiện này.");
        if (active.Count >= Capacity)
            throw new InvalidOperationException("Sự kiện đã đủ chỗ.");
        var registration = new Registration(member.Id, Id);
        _registrations.Add(registration);
        return registration;
    }
}
