using EduHub.Ch02.Abstractions;
using EduHub.Ch02.Domain;

namespace EduHub.Ch02.Infrastructure;

public class InMemoryClubRepository : IClubRepository
{
    private readonly Dictionary<Guid, Club> _clubs = new();
    public Club? GetById(Guid id) => _clubs.GetValueOrDefault(id);
    public void Add(Club club) => _clubs.Add(club.Id, club);
}

/// <summary>Decorator: thêm ghi log, không sửa repository gốc (OCP).</summary>
public class LoggingClubRepository(IClubRepository inner, Action<string> log) : IClubRepository
{
    public Club? GetById(Guid id) => inner.GetById(id);

    public void Add(Club club)
    {
        inner.Add(club);
        log($"[Log] Đã lưu CLB {club.Name}");
    }
}
