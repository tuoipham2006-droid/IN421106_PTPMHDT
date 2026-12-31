namespace EduHub.Ch02.Domain;

/// <summary>Câu lạc bộ sinh viên.</summary>
public class Club
{
    private readonly List<Member> _members = new();

    public Guid Id { get; } = Guid.NewGuid();
    public string Name { get; }
    public string Description { get; }
    public IReadOnlyList<Member> Members => _members;

    private Club(string name, string description) => (Name, Description) = (name, description);

    public static Club Create(string name, string description)
    {
        if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(description))
            throw new ArgumentException("Tên và mô tả CLB không được để trống.");
        return new Club(name.Trim(), description.Trim());
    }

    public void AddMember(Member member)
    {
        if (_members.Any(m => m.StudentCode == member.StudentCode))
            throw new InvalidOperationException("Sinh viên đã ở trong CLB.");
        _members.Add(member);
    }
}
