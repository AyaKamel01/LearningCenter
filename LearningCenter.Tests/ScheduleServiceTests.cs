using LearningCenter.BLL.DTOs;
using LearningCenter.BLL.Services;
using LearningCenter.DAL.Entities;
using LearningCenter.DAL.Repositories;
using Moq;
using Xunit;

namespace LearningCenter.Tests;

public class ScheduleServiceTests
{
    private readonly Mock<IScheduleRepository> _scheduleRepo = new();
    private readonly Mock<IGroupRepository> _groupRepo = new();

    private static readonly TimeOnly Start = new(9, 0);
    private static readonly TimeOnly End = new(10, 0);

    private ScheduleService CreateService() =>
        new ScheduleService(_scheduleRepo.Object, _groupRepo.Object);

    private static CreateScheduleDto ValidDto() => new()
    {
        GroupId = 1,
        Day = DayOfWeek.Monday,
        StartTime = Start,
        EndTime = End,
        Room = "Room 1"
    };

    [Fact]
    public async Task CreateAsync_EndBeforeStart_ReturnsInvalidTime()
    {
        var dto = ValidDto();
        dto.EndTime = new TimeOnly(8, 0);

        var result = await CreateService().CreateAsync(dto);

        Assert.Equal(ScheduleSaveStatus.InvalidTime, result.Status);
        _scheduleRepo.Verify(r => r.AddAsync(It.IsAny<Schedule>()), Times.Never);
    }

    [Fact]
    public async Task CreateAsync_MissingGroup_ReturnsGroupNotFound()
    {
        _groupRepo.Setup(r => r.GetByIdAsync(1)).ReturnsAsync((Group?)null);

        var result = await CreateService().CreateAsync(ValidDto());

        Assert.Equal(ScheduleSaveStatus.GroupNotFound, result.Status);
    }

    [Fact]
    public async Task CreateAsync_TeacherHasOverlap_ReturnsTeacherConflict()
    {
        _groupRepo.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(new Group { Id = 1, Name = "Group A", TeacherId = 5 });
        _scheduleRepo.Setup(r => r.HasTeacherConflictAsync(5, DayOfWeek.Monday, Start, End, null)).ReturnsAsync(true);

        var result = await CreateService().CreateAsync(ValidDto());

        Assert.Equal(ScheduleSaveStatus.TeacherConflict, result.Status);
        _scheduleRepo.Verify(r => r.AddAsync(It.IsAny<Schedule>()), Times.Never);
    }

    [Fact]
    public async Task CreateAsync_NoConflict_ReturnsSuccess()
    {
        _groupRepo.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(new Group { Id = 1, Name = "Group A", TeacherId = 5 });
        _scheduleRepo.Setup(r => r.HasTeacherConflictAsync(5, DayOfWeek.Monday, Start, End, null)).ReturnsAsync(false);
        _scheduleRepo.Setup(r => r.AddAsync(It.IsAny<Schedule>()))
            .ReturnsAsync((Schedule s) => { s.Id = 1; return s; });

        var result = await CreateService().CreateAsync(ValidDto());

        Assert.Equal(ScheduleSaveStatus.Success, result.Status);
        Assert.NotNull(result.Schedule);
    }

    [Fact]
    public async Task UpdateAsync_TeacherHasOverlap_ReturnsTeacherConflict()
    {
        _scheduleRepo.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(new Schedule { Id = 1, GroupId = 1 });
        _groupRepo.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(new Group { Id = 1, Name = "Group A", TeacherId = 5 });
        _scheduleRepo.Setup(r => r.HasTeacherConflictAsync(5, DayOfWeek.Monday, Start, End, 1)).ReturnsAsync(true);

        var result = await CreateService().UpdateAsync(1, new UpdateScheduleDto
        {
            GroupId = 1,
            Day = DayOfWeek.Monday,
            StartTime = Start,
            EndTime = End
        });

        Assert.Equal(ScheduleSaveStatus.TeacherConflict, result.Status);
        _scheduleRepo.Verify(r => r.UpdateAsync(It.IsAny<Schedule>()), Times.Never);
    }
}