using LearningCenter.BLL.DTOs;
using LearningCenter.BLL.Services;
using LearningCenter.DAL.Entities;
using LearningCenter.DAL.Repositories;
using Moq;
using Xunit;

namespace LearningCenter.Tests;

public class AttendanceServiceTests
{
    private readonly Mock<IAttendanceRepository> _attendanceRepo = new();
    private readonly Mock<IStudentRepository> _studentRepo = new();
    private readonly Mock<IGroupRepository> _groupRepo = new();

    private AttendanceService CreateService() =>
        new AttendanceService(_attendanceRepo.Object, _studentRepo.Object, _groupRepo.Object);

    [Fact]
    public async Task GetPercentageAsync_ThreePresentOutOfFour_Returns75()
    {
        _studentRepo.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(new Student { Id = 1, FullName = "Ahmed" });
        _attendanceRepo.Setup(r => r.GetByStudentIdAsync(1)).ReturnsAsync(new List<Attendance>
        {
            new() { IsPresent = true },
            new() { IsPresent = true },
            new() { IsPresent = true },
            new() { IsPresent = false }
        });

        var result = await CreateService().GetPercentageAsync(1);

        Assert.NotNull(result);
        Assert.Equal(4, result!.TotalSessions);
        Assert.Equal(3, result.PresentCount);
        Assert.Equal(1, result.AbsentCount);
        Assert.Equal(75.0, result.Percentage);
    }

    [Fact]
    public async Task GetPercentageAsync_NoRecords_ReturnsZero()
    {
        _studentRepo.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(new Student { Id = 1, FullName = "Ahmed" });
        _attendanceRepo.Setup(r => r.GetByStudentIdAsync(1)).ReturnsAsync(new List<Attendance>());

        var result = await CreateService().GetPercentageAsync(1);

        Assert.Equal(0.0, result!.Percentage);
    }

    [Fact]
    public async Task GetPercentageAsync_MissingStudent_ReturnsNull()
    {
        _studentRepo.Setup(r => r.GetByIdAsync(999)).ReturnsAsync((Student?)null);

        var result = await CreateService().GetPercentageAsync(999);

        Assert.Null(result);
    }

    [Fact]
    public async Task CreateAsync_AlreadyRecorded_ReturnsAlreadyRecorded()
    {
        var date = new DateOnly(2026, 12, 7);
        _studentRepo.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(new Student { Id = 1, FullName = "Ahmed" });
        _groupRepo.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(new Group { Id = 1, Name = "Group A" });
        _attendanceRepo.Setup(r => r.ExistsAsync(1, 1, date)).ReturnsAsync(true);

        var result = await CreateService().CreateAsync(
            new CreateAttendanceDto { StudentId = 1, GroupId = 1, Date = date, IsPresent = true });

        Assert.Equal(CreateAttendanceStatus.AlreadyRecorded, result.Status);
        _attendanceRepo.Verify(r => r.AddAsync(It.IsAny<Attendance>()), Times.Never);
    }

    [Fact]
    public async Task CreateAsync_ValidRequest_ReturnsCreated()
    {
        var date = new DateOnly(2026, 12, 7);
        var student = new Student { Id = 1, FullName = "Ahmed" };
        var group = new Group { Id = 1, Name = "Group A" };

        _studentRepo.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(student);
        _groupRepo.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(group);
        _attendanceRepo.Setup(r => r.ExistsAsync(1, 1, date)).ReturnsAsync(false);
        _attendanceRepo.Setup(r => r.AddAsync(It.IsAny<Attendance>()))
            .ReturnsAsync((Attendance a) =>
            {
                a.Student = student;
                a.Group = group;
                return a;
            });

        var result = await CreateService().CreateAsync(
            new CreateAttendanceDto { StudentId = 1, GroupId = 1, Date = date, IsPresent = true });

        Assert.Equal(CreateAttendanceStatus.Created, result.Status);
        Assert.NotNull(result.Attendance);
    }
}