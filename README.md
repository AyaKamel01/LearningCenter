# Learning Center Management System

A backend system for managing a learning center: teachers, subjects, groups, schedules, students, bookings, attendance, exams and grades. Built as a graduation project with ASP.NET Core Web API and a 3-tier architecture.

## Tech Stack

- ASP.NET Core Web API (.NET)
- Entity Framework Core
- SQL Server
- Swagger / OpenAPI
- xUnit + Moq (unit tests)
- WebApplicationFactory + in-memory database (integration tests)

## Architecture

The solution follows a 3-tier architecture:

```
LearningCenter.API    -> Controllers, Program.cs (DI setup), Swagger
LearningCenter.BLL    -> Services, DTOs, business rules
LearningCenter.DAL    -> Entities, DbContext, Repositories, Migrations
LearningCenter.Tests  -> Unit and integration tests
```

Rules:

- Controllers talk only to Services (never to Repositories or the DbContext).
- Services contain all business rules and talk to Repositories.
- Repositories are the only layer that touches the database.

Project references: `API -> BLL, DAL` / `BLL -> DAL` / `DAL -> (none)`.
The API references DAL only to register the DbContext and Repositories in dependency injection.

## Features

- CRUD for Teachers, Subjects, Students, Groups, Schedules and Exams
- Bookings with seat limits and a waiting list
- Attendance tracking and attendance percentage
- Grades and average grade calculation

## Business Rules

**Bookings**
- A student cannot book the same group twice.
- A student cannot book two groups with overlapping schedules.
- If a group is full, the student is added to the waiting list.
- When a booking is cancelled, the first student on the waiting list is confirmed.

**Schedules**
- A teacher cannot have two overlapping sessions on the same day.
- End time must be after start time, and the group must exist.

**Groups**
- The teacher and the subject must exist when creating or updating a group.

**Attendance**
- Attendance cannot be recorded twice for the same student on the same day.
- Attendance percentage is calculated per student.

**Grades**
- A grade cannot exceed the exam's maximum score.
- A student cannot have two grades for the same exam.
- The average grade is calculated per student.

## Getting Started

### Prerequisites

- .NET SDK
- SQL Server (LocalDB or full)
- Visual Studio 2022 or later (or the `dotnet` CLI)

### Setup

```bash
git clone https://github.com/AyaKamel01/LearningCenter.git
cd LearningCenter
```

1. Set your connection string in `LearningCenter.API/appsettings.json` under `ConnectionStrings`.
2. Apply the database migrations:

```bash
dotnet ef database update --project LearningCenter.DAL --startup-project LearningCenter.API
```

3. Run the API:

```bash
dotnet run --project LearningCenter.API
```

4. Open Swagger at `https://localhost:<port>/swagger`.

## Quick Demo Scenario

Using Swagger, in this order:

1. `POST /api/Teachers` - create a teacher
2. `POST /api/Subjects` - create a subject
3. `POST /api/Groups` - create a group with the teacher and subject
4. `POST /api/Schedules` - add a schedule for the group
5. `POST /api/Students` - create a student
6. `POST /api/Bookings` - book the student in the group
7. `GET /api/Bookings/group/{id}/seats` - available seats decrease by one

## Running the Tests

```bash
dotnet test
```

The test suite contains 34 tests (27 unit tests and 7 integration tests) covering the core business rules: bookings, schedules, groups, attendance, grades and the Teachers API.

## Team

- Aya Kamel
- Doaa Ali
