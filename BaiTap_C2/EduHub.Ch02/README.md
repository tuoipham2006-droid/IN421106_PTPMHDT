# EduHub - Chương 2: SOLID, Design Pattern, Unit Test

- SRP: domain, service, hạ tầng tách riêng.
- OCP: thêm báo cáo mới bằng cách thêm một `IReportStrategy`.
- LSP: các lớp cài đặt thay thế được cho interface.
- ISP: `IClubReader` tách khỏi `IClubRepository`.
- DIP: `EventService` phụ thuộc vào interface.
- Pattern: Factory, Decorator, Strategy, Observer.

## Chạy (.NET 10)

    dotnet run --project EduHub.Ch02
    dotnet test EduHub.Ch02.Tests
