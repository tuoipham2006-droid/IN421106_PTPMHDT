namespace EduHub.Ch01.Domain;

public enum RegistrationStatus { Pending, Confirmed, Cancelled }

/// <summary>Phiếu đăng ký sự kiện.</summary>
public class Registration
{
    public Guid Id { get; } = Guid.NewGuid();
    public Guid MemberId { get; }
    public Guid EventId { get; }
    public RegistrationStatus Status { get; private set; } = RegistrationStatus.Pending;
    public CheckIn? CheckIn { get; private set; }

    internal Registration(Guid memberId, Guid eventId) => (MemberId, EventId) = (memberId, eventId);

    public void Confirm()
    {
        if (Status != RegistrationStatus.Pending)
            throw new InvalidOperationException($"Không thể xác nhận phiếu ở trạng thái {Status}.");
        Status = RegistrationStatus.Confirmed;
    }

    public void Cancel()
    {
        if (Status == RegistrationStatus.Cancelled || CheckIn is not null)
            throw new InvalidOperationException("Không thể huỷ phiếu này.");
        Status = RegistrationStatus.Cancelled;
    }

    public CheckIn DoCheckIn(string method)
    {
        if (Status != RegistrationStatus.Confirmed)
            throw new InvalidOperationException("Chỉ phiếu đã xác nhận mới được check-in.");
        if (CheckIn is not null)
            throw new InvalidOperationException("Phiếu này đã check-in.");
        return CheckIn = new CheckIn(Id, method);
    }
}
