using LearningCenter.BLL.DTOs;
using LearningCenter.BLL.Services;
using LearningCenter.DAL.Entities;
using LearningCenter.DAL.Repositories;
using Moq;
using Xunit;

namespace LearningCenter.Tests;

public class BookingServiceTests
{
    private readonly Mock<IBookingRepository> _bookingRepo = new();
    private readonly Mock<IStudentRepository> _studentRepo = new();
    private readonly Mock<IGroupRepository> _groupRepo = new();

    private BookingService CreateService() =>
        new BookingService(_bookingRepo.Object, _studentRepo.Object, _groupRepo.Object);

    private void SetupValidScenario()
    {
        var student = new Student { Id = 1, FullName = "Ahmed" };
        var group = new Group { Id = 1, Name = "Group A" };

        _studentRepo.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(student);
        _groupRepo.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(group);
        _bookingRepo.Setup(r => r.ExistsActiveAsync(1, 1)).ReturnsAsync(false);
        _bookingRepo.Setup(r => r.HasStudentScheduleConflictAsync(1, 1)).ReturnsAsync(false);
        _bookingRepo.Setup(r => r.CountActiveByGroupAsync(1)).ReturnsAsync(0);
        _bookingRepo.Setup(r => r.AddAsync(It.IsAny<Booking>()))
            .ReturnsAsync((Booking b) =>
            {
                b.Student = student;
                b.Group = group;
                return b;
            });
    }

    [Fact]
    public async Task CreateAsync_StudentNotFound_ReturnsStudentNotFound()
    {
        // Arrange: الطالب مش موجود
        _studentRepo.Setup(r => r.GetByIdAsync(1)).ReturnsAsync((Student?)null);

        var service = CreateService();

        // Act
        var result = await service.CreateAsync(new CreateBookingDto { StudentId = 1, GroupId = 1 });

        // Assert
        Assert.Equal(CreateBookingStatus.StudentNotFound, result.Status);
        _bookingRepo.Verify(r => r.AddAsync(It.IsAny<Booking>()), Times.Never);
    }

    [Fact]
    public async Task CreateAsync_ValidRequest_CreatesPendingBooking()
    {
        // Arrange: كل الشروط سليمة
        SetupValidScenario();

        var service = CreateService();

        // Act
        var result = await service.CreateAsync(new CreateBookingDto { StudentId = 1, GroupId = 1 });

        // Assert
        Assert.Equal(CreateBookingStatus.Created, result.Status);
        Assert.NotNull(result.Booking);
        Assert.Equal("Pending", result.Booking!.Status);
    }

    [Fact]
    public async Task CreateAsync_AlreadyBooked_ReturnsAlreadyBooked()
    {
        SetupValidScenario();
        _bookingRepo.Setup(r => r.ExistsActiveAsync(1, 1)).ReturnsAsync(true);

        var result = await CreateService().CreateAsync(new CreateBookingDto { StudentId = 1, GroupId = 1 });

        Assert.Equal(CreateBookingStatus.AlreadyBooked, result.Status);
        _bookingRepo.Verify(r => r.AddAsync(It.IsAny<Booking>()), Times.Never);
    }

    [Fact]
    public async Task CreateAsync_StudentScheduleConflict_ReturnsConflict()
    {
        SetupValidScenario();
        _bookingRepo.Setup(r => r.HasStudentScheduleConflictAsync(1, 1)).ReturnsAsync(true);

        var result = await CreateService().CreateAsync(new CreateBookingDto { StudentId = 1, GroupId = 1 });

        Assert.Equal(CreateBookingStatus.StudentScheduleConflict, result.Status);
        _bookingRepo.Verify(r => r.AddAsync(It.IsAny<Booking>()), Times.Never);
    }

    [Fact]
    public async Task CreateAsync_FullGroup_CreatesWaitingBooking()
    {
        SetupValidScenario();
        _bookingRepo.Setup(r => r.CountActiveByGroupAsync(1)).ReturnsAsync(30);

        var result = await CreateService().CreateAsync(new CreateBookingDto { StudentId = 1, GroupId = 1 });

        Assert.Equal(CreateBookingStatus.Created, result.Status);
        Assert.Equal("Waiting", result.Booking!.Status);
    }

    [Fact]
    public async Task CancelAsync_ConfirmedBooking_PromotesFirstWaiting()
    {
        var student = new Student { Id = 1, FullName = "Ahmed" };
        var group = new Group { Id = 1, Name = "Group A" };

        var booking = new Booking
        {
            Id = 1,
            StudentId = 1,
            GroupId = 1,
            Status = BookingStatus.Confirmed,
            IsActive = true,
            Student = student,
            Group = group
        };
        var waiting = new Booking
        {
            Id = 2,
            StudentId = 2,
            GroupId = 1,
            Status = BookingStatus.Waiting,
            IsActive = true,
            Student = student,
            Group = group
        };

        _bookingRepo.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(booking);
        _bookingRepo.Setup(r => r.CountActiveByGroupAsync(1)).ReturnsAsync(29);
        _bookingRepo.Setup(r => r.GetWaitingByGroupAsync(1)).ReturnsAsync(new List<Booking> { waiting });

        var result = await CreateService().CancelAsync(1);

        Assert.Equal("Cancelled", result!.Status);
        Assert.False(booking.IsActive);
        Assert.Equal(BookingStatus.Confirmed, waiting.Status);
        _bookingRepo.Verify(r => r.UpdateAsync(waiting), Times.Once);
    }
}