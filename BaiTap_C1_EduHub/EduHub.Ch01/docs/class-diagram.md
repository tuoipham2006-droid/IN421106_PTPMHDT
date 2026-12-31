# Sơ đồ lớp - EduHub

```mermaid
classDiagram
    class Member { +Guid Id
        +string Name
        +string Email
        +string StudentCode }
    class Club { +Guid Id
        +string Name
        +string Description
        +AddMember(member) }
    class Event { +Guid Id
        +Guid ClubId
        +string Title
        +DateTime Date
        +int Capacity
        +bool IsOnline
        +Register(member) Registration }
    class Registration { +Guid Id
        +Guid MemberId
        +RegistrationStatus Status
        +Confirm()
        +Cancel()
        +DoCheckIn(method) CheckIn }
    class CheckIn { +Guid RegistrationId
        +string Method
        +DateTime CheckedInAt
        +Summary() }
    Club "1" o-- "*" Member
    Club "1" --> "*" Event
    Member "1" --> "*" Registration
    Event "1" *-- "*" Registration
    Registration "1" *-- "0..1" CheckIn
```
