using System.ComponentModel.DataAnnotations;

namespace LearningCenter.BLL.DTOs;

public class CreateGradeDto
{
    [Range(1, int.MaxValue)]
    public int StudentId { get; set; }

    [Range(1, int.MaxValue)]
    public int ExamId { get; set; }

    [Range(typeof(decimal), "0", "1000")]
    public decimal Score { get; set; }

    public string? Notes { get; set; }
}