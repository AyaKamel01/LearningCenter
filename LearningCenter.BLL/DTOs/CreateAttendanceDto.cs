using System.ComponentModel.DataAnnotations;

namespace LearningCenter.BLL.DTOs;

public class CreateAttendanceDto
{
    [Range(1, int.MaxValue)]
    public int StudentId { get; set; }

    [Range(1, int.MaxValue)]
    public int GroupId { get; set; }

    public DateOnly Date { get; set; }
    public bool IsPresent { get; set; }
    public string? Notes { get; set; }
}