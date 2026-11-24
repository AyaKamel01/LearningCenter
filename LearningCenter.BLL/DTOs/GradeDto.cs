namespace LearningCenter.BLL.DTOs;

public class GradeDto
{
    public int Id { get; set; }
    public int StudentId { get; set; }
    public string StudentName { get; set; } = "";
    public int ExamId { get; set; }
    public string ExamTitle { get; set; } = "";
    public decimal MaxScore { get; set; }
    public decimal Score { get; set; }
    public string? Notes { get; set; }
}