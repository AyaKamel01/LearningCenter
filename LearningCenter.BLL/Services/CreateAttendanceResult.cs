using LearningCenter.BLL.DTOs;

namespace LearningCenter.BLL.Services;

public enum CreateAttendanceStatus
{
    Created,
    StudentNotFound,
    GroupNotFound,
    AlreadyRecorded
}

public class CreateAttendanceResult
{
    public CreateAttendanceStatus Status { get; set; }
    public AttendanceDto? Attendance { get; set; }
}