using System.Text;
using EduHub.Ch02.Domain;
using EduHub.Ch02.Infrastructure;
using EduHub.Ch02.Services;

Console.OutputEncoding = Encoding.UTF8;

var repository = new LoggingClubRepository(new InMemoryClubRepository(), Console.WriteLine);
var club = Club.Create("Tech Club", "CLB Công nghệ thông tin");
club.AddMember(Member.Create("Nguyễn Văn An", "an@example.com", "SV001"));
repository.Add(club);

var observer = new MemberObserver(NotifierFactory.Create(Channel.Email));
var service = new EventService(repository, [observer]);
var ev = service.CreateEvent(club.Id, "Workshop SOLID", DateTime.Now.AddDays(5), 50, false);
ev.Register(club.Members[0]).Confirm();

Console.WriteLine(new TextReport().Render(service.Events));
Console.WriteLine(new CsvReport().Render(service.Events));
NotifierFactory.Create(Channel.Sms).Send("0900000000", "Nhắc lịch sự kiện");
