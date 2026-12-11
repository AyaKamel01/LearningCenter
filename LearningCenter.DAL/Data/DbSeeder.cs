using LearningCenter.DAL.Entities;
using Microsoft.EntityFrameworkCore;

namespace LearningCenter.DAL.Data;

/// <summary>
/// Adds demo data the first time the app runs on an empty SQL Server database.
/// It does nothing if teachers already exist, and does nothing on the
/// in-memory database used by the integration tests.
/// </summary>
public static class DbSeeder
{
    public static void Seed(ApplicationDbContext db)
    {
        if (!db.Database.IsRelational()) return;
        if (db.Teachers.Any()) return;

        var teachers = new[]
        {
            new Teacher { FullName = "Ahmed Hassan", Phone = "01000000001", Specialization = "Math" },
            new Teacher { FullName = "Mona Samir", Phone = "01000000002", Specialization = "Physics" },
            new Teacher { FullName = "Khaled Mostafa", Phone = "01000000003", Specialization = "English" }
        };
        var subjects = new[]
        {
            new Subject { Name = "Math", Description = "Secondary school math" },
            new Subject { Name = "Physics", Description = "Secondary school physics" },
            new Subject { Name = "English", Description = "English language" }
        };
        var students = new[]
        {
            new Student { FullName = "Omar Ali", Phone = "01100000001", ParentPhone = "01200000001" },
            new Student { FullName = "Salma Hany", Phone = "01100000002", ParentPhone = "01200000002" },
            new Student { FullName = "Youssef Adel", Phone = "01100000003", ParentPhone = "01200000003" },
            new Student { FullName = "Nour Tarek", Phone = "01100000004", ParentPhone = "01200000004" },
            new Student { FullName = "Mariam Sherif", Phone = "01100000005", ParentPhone = "01200000005" }
        };

        // 30 extra students who will fill "English - Group A" (capacity 30).
        var fillers = Enumerable.Range(1, 30)
            .Select(i => new Student { FullName = $"Student {i:00}" })
            .ToArray();

        db.Teachers.AddRange(teachers);
        db.Subjects.AddRange(subjects);
        db.Students.AddRange(students);
        db.Students.AddRange(fillers);
        db.SaveChanges();

        var groups = new[]
        {
            new Group { Name = "Math - Group A", TeacherId = teachers[0].Id, SubjectId = subjects[0].Id },
            new Group { Name = "Math - Group B", TeacherId = teachers[0].Id, SubjectId = subjects[0].Id },
            new Group { Name = "Physics - Group A", TeacherId = teachers[1].Id, SubjectId = subjects[1].Id },
            new Group { Name = "English - Group A", TeacherId = teachers[2].Id, SubjectId = subjects[2].Id }
        };
        db.Groups.AddRange(groups);
        db.SaveChanges();

        db.Schedules.AddRange(
            // Math A and Physics A overlap on Saturday: a student cannot book both.
            new Schedule { GroupId = groups[0].Id, Day = DayOfWeek.Saturday, StartTime = new TimeOnly(16, 0), EndTime = new TimeOnly(17, 30), Room = "Room 1" },
            new Schedule { GroupId = groups[2].Id, Day = DayOfWeek.Saturday, StartTime = new TimeOnly(16, 30), EndTime = new TimeOnly(18, 0), Room = "Room 2" },
            // No clash with anything.
            new Schedule { GroupId = groups[1].Id, Day = DayOfWeek.Monday, StartTime = new TimeOnly(18, 0), EndTime = new TimeOnly(19, 30), Room = "Room 2" },
            new Schedule { GroupId = groups[3].Id, Day = DayOfWeek.Sunday, StartTime = new TimeOnly(17, 0), EndTime = new TimeOnly(18, 30), Room = "Room 3" }
        );
        db.SaveChanges();

        // English - Group A is FULL: 30 active bookings.
        // The next booking for this group goes to the waiting list.
        db.Bookings.AddRange(fillers.Select(f => new Booking
        {
            StudentId = f.Id,
            GroupId = groups[3].Id,
            Status = BookingStatus.Confirmed
        }));
        db.SaveChanges();
    }
}