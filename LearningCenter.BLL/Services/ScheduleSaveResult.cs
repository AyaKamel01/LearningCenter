using LearningCenter.BLL.DTOs;

namespace LearningCenter.BLL.Services;

public enum ScheduleSaveStatus
{
    Success,
    NotFound,
    GroupNotFound,
    InvalidTime,
    TeacherConflict
}

public class ScheduleSaveResult
{
    public ScheduleSaveStatus Status { get; set; }
    public ScheduleDto? Schedule { get; set; }
}