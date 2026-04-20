using RoomBookingApi.Models;

namespace RoomBookingApi;

public static class DataStore
{
    public static List<Room> Rooms { get; } =
    [
        new Room { Id = 1, Name = "Lecture Hall A1", BuildingCode = "A", Floor = 0, Capacity = 80, HasProjector = true,  IsActive = true  },
        new Room { Id = 2, Name = "Lab 204",          BuildingCode = "B", Floor = 2, Capacity = 24, HasProjector = true,  IsActive = true  },
        new Room { Id = 3, Name = "Seminar Room B3",  BuildingCode = "B", Floor = 3, Capacity = 16, HasProjector = false, IsActive = true  },
        new Room { Id = 4, Name = "Conference C1",    BuildingCode = "C", Floor = 1, Capacity = 40, HasProjector = true,  IsActive = true  },
        new Room { Id = 5, Name = "Old Lab A0",       BuildingCode = "A", Floor = 0, Capacity = 12, HasProjector = false, IsActive = false },
    ];

    public static List<Reservation> Reservations { get; } =
    [
        new Reservation { Id = 1, RoomId = 1, OrganizerName = "Jan Nowak",      Topic = "Introduction to C#",       Date = new DateOnly(2026, 5, 10), StartTime = new TimeOnly(8,  0), EndTime = new TimeOnly(10, 0),  Status = "confirmed" },
        new Reservation { Id = 2, RoomId = 1, OrganizerName = "Maria Wiśniewska", Topic = "ASP.NET Core Basics",    Date = new DateOnly(2026, 5, 10), StartTime = new TimeOnly(11, 0), EndTime = new TimeOnly(13, 0), Status = "planned"   },
        new Reservation { Id = 3, RoomId = 2, OrganizerName = "Anna Kowalska",  Topic = "HTTP and REST Workshop",   Date = new DateOnly(2026, 5, 10), StartTime = new TimeOnly(10, 0), EndTime = new TimeOnly(12,30), Status = "confirmed" },
        new Reservation { Id = 4, RoomId = 3, OrganizerName = "Piotr Zając",    Topic = "Docker Fundamentals",      Date = new DateOnly(2026, 5, 12), StartTime = new TimeOnly(9,  0), EndTime = new TimeOnly(11, 0),  Status = "planned"   },
        new Reservation { Id = 5, RoomId = 4, OrganizerName = "Katarzyna Maj",  Topic = "Agile & Scrum",            Date = new DateOnly(2026, 5, 14), StartTime = new TimeOnly(13, 0), EndTime = new TimeOnly(15, 0), Status = "cancelled" },
        new Reservation { Id = 6, RoomId = 2, OrganizerName = "Tomasz Lewicki", Topic = "Git Advanced Techniques",  Date = new DateOnly(2026, 5, 15), StartTime = new TimeOnly(14, 0), EndTime = new TimeOnly(16, 0), Status = "confirmed" },
    ];

    public static int NextRoomId => Rooms.Count == 0 ? 1 : Rooms.Max(r => r.Id) + 1;
    public static int NextReservationId => Reservations.Count == 0 ? 1 : Reservations.Max(r => r.Id) + 1;
}