using LearningCenter.BLL.DTOs;

namespace LearningCenter.BLL.Services;

public enum CreateBookingStatus
{
    Created,
    StudentNotFound,
    GroupNotFound,
    AlreadyBooked,
    GroupFull,
    StudentScheduleConflict
}

public class CreateBookingResult
{
    public CreateBookingStatus Status { get; set; }
    public BookingDto? Booking { get; set; }
}