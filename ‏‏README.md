# Learning Center Management System

A backend system for managing a learning center: teachers, subjects, groups, schedules, students, bookings, attendance, exams and grades. Built as a graduation project with ASP.NET Core Web API.

## Technologies

- ASP.NET Core Web API (.NET 10)
- Entity Framework Core (Migrations)
- SQL Server (LocalDB or full SQL Server)
- Swagger for API documentation and testing
- xUnit and Moq for unit tests
- WebApplicationFactory with an in-memory database for integration tests

## Architecture

The solution uses a 3-tier architecture:

| Project | Role |
|---|---|
| `LearningCenter.API` | Controllers, Program.cs, dependency injection |
| `LearningCenter.BLL` | Services (business rules) and DTOs |
| `LearningCenter.DAL` | Entities, DbContext, Repositories, Migrations, demo data seeder |
| `LearningCenter.Tests` | Unit and integration tests |

Layer rules:

- Controllers talk to Services only.
- Services hold the business rules.
- Repositories are the only classes that touch the database.

## Features

- CRUD for students, teachers, subjects, groups, schedules, exams and grades
- Booking with a fixed capacity of 30 students per group, and a waiting list when the group is full
- Attendance tracking with attendance percentage per student
- Grades with average per student and per exam

## Business rules

**Bookings**
- A student cannot book the same group twice.
- A student cannot book two groups with overlapping schedules.
- When a group is full, the booking is saved with the status `Waiting`.
- Booking statuses: `Pending`, `Confirmed`, `Cancelled`, `Waiting`.
- Cancelling a booking that held a seat confirms the oldest waiting student automatically.

**Schedules**
- A teacher cannot have two overlapping schedules.
- The end time must be after the start time.
- The group must exist.

**Groups**
- The teacher and the subject must exist.

**Attendance**
- The same student cannot be recorded twice on the same day in the same group.

**Grades**
- A score cannot be higher than the exam's maximum score.
- A student cannot have two grades for the same exam.

## Getting started

**Requirements:** .NET 10 SDK, Visual Studio 2022 or later, SQL Server (LocalDB is enough).

1. Clone the repository:
   ```bash
   git clone https://github.com/AyaKamel01/LearningCenter.git
   ```
2. Open `LearningCenter.slnx` in Visual Studio.
3. In `LearningCenter.API/appsettings.json`, set `ConnectionStrings:DefaultConnection` to your SQL Server.
4. Run `LearningCenter.API` (F5) and open Swagger.

The database and all tables are created automatically on startup by applying the migrations. No manual database command is needed.

## Demo data

On startup, if the database has no teachers, demo data is loaded automatically:

- 3 teachers, 3 subjects, and several groups with schedules
- Named students (Omar, Salma, Youssef, Nour, Mariam) with no bookings
- A full group (30 students already booked), so the waiting list can be shown right away

To reset the demo data, delete the `LearningCenterDb` database and run the project again.

## Quick scenario (Swagger)

1. Create a teacher: `POST /api/Teachers`
2. Create a subject: `POST /api/Subjects`
3. Create a group with the teacher and subject: `POST /api/Groups`
4. Add a schedule for the group: `POST /api/Schedules`
5. Create a student: `POST /api/Students`
6. Book the student in the group: `POST /api/Bookings`
7. Check the seats: `GET /api/Bookings/group/{groupId}/seats` (one fewer)

## Running the tests

```bash
dotnet test
```

The solution has 34 tests: 27 unit tests and 7 integration tests.

## Team

- Aya Kamel
- Doaa Ali
