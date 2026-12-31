namespace EduHub.Ch01.Domain;

/// <summary>Sinh viên là thành viên CLB.</summary>
public class Member
{
    public Guid Id { get; } = Guid.NewGuid();
    public string Name { get; }
    public string Email { get; }
    public string StudentCode { get; }

    private Member(string name, string email, string studentCode) =>
        (Name, Email, StudentCode) = (name, email, studentCode);

    public static Member Create(string name, string email, string studentCode)
    {
        if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(studentCode))
            throw new ArgumentException("Tên và MSSV không được để trống.");
        if (string.IsNullOrWhiteSpace(email) || !email.Contains('@'))
            throw new ArgumentException("Email không hợp lệ.");
        return new Member(name.Trim(), email.Trim(), studentCode.Trim());
    }
}
