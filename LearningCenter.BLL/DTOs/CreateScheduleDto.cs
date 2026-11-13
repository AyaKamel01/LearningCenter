using System.ComponentModel.DataAnnotations;

namespace LearningCenter.BLL.DTOs;

public class CreateScheduleDto
{
    [Required]
    public int GroupId { get; set; }

    [Required]
    public DayOfWeek Day { get; set; }

    [Required]
    public TimeOnly StartTime { get; set; }

    [Required]
    public TimeOnly EndTime { get; set; }

    public string? Room { get; set; }
}