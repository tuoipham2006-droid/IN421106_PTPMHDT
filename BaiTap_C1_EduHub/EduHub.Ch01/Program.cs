using System.Text;
using EduHub.Ch01.Domain;

Console.OutputEncoding = Encoding.UTF8;
void Header(string title) => Console.WriteLine($"\n===== {title} =====");
void Try(Action action)
{
    try { action(); }
    catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
    {
        Console.WriteLine($"[Lỗi] {ex.Message}");
    }
}

Header("1. Tạo CLB và thành viên");
var club = Club.Create("Tech Club", "CLB Công nghệ thông tin");
var an = Member.Create("Nguyễn Văn An", "an@example.com", "SV001");
var binh = Member.Create("Trần Thị Bình", "binh@example.com", "SV002");
var cuong = Member.Create("Lê Hoàng Cường", "cuong@example.com", "SV003");
foreach (var m in new[] { an, binh, cuong }) club.AddMember(m);
Console.WriteLine($"{club.Name}: {club.Members.Count} thành viên");

Header("2. Tạo sự kiện");
var workshop = Event.Create(club.Id, "Workshop Lập trình hướng đối tượng", DateTime.Now.AddDays(7), 2, false);
Console.WriteLine($"{workshop.Title} | {workshop.Date:dd/MM/yyyy} | Sức chứa: {workshop.Capacity}");

Header("3. Đăng ký và xác nhận");
var first = workshop.Register(an);
var second = workshop.Register(binh);
first.Confirm();
second.Confirm();
Console.WriteLine($"An: {first.Status} | Bình: {second.Status}");

Header("4. Check-in");
Console.WriteLine(first.DoCheckIn("QR Code").Summary());

Header("5. Báo cáo tham dự");
Console.WriteLine($"Đăng ký: {workshop.Registrations.Count}/{workshop.Capacity} | Check-in: {workshop.Registrations.Count(r => r.CheckIn is not null)}");
foreach (var r in workshop.Registrations)
{
    var member = club.Members.First(m => m.Id == r.MemberId);
    Console.WriteLine($"- {member.Name} | {r.Status} | {(r.CheckIn is null ? "Vắng" : "Có mặt")}");
}

Header("6. Kiểm thử luật nghiệp vụ");
Try(() => workshop.Register(cuong));
Try(() => workshop.Register(an));
Try(() => first.DoCheckIn("Manual"));
Try(() => club.AddMember(an));
Try(() => Member.Create("Dũng", "email-sai", "SV004"));
