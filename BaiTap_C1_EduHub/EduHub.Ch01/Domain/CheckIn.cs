namespace EduHub.Ch01.Domain;

/// <summary>Bản ghi điểm danh.</summary>
public class CheckIn
{
    public Guid RegistrationId { get; }
    public string Method { get; }
    public DateTime CheckedInAt { get; } = DateTime.Now;

    internal CheckIn(Guid registrationId, string method) => (RegistrationId, Method) = (registrationId, method);

    public string Summary() => $"Check-in lúc {CheckedInAt:HH:mm dd/MM/yyyy} bằng {Method}";
}
