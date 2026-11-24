using System.ComponentModel.DataAnnotations;

namespace LearningCenter.BLL.DTOs;

public class CreateExamDto
{
    [Required]
    [StringLength(200)]
    public string Title { get; set; } = "";

    [Range(1, int.MaxValue)]
    public int GroupId { get; set; }

    public DateOnly ExamDate { get; set; }

    [Range(typeof(decimal), "0.01", "1000")]
    public decimal MaxScore { get; set; }
}