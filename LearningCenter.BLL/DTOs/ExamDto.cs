namespace LearningCenter.BLL.DTOs;

public class ExamDto
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public int GroupId { get; set; }
    public string GroupName { get; set; } = "";
    public DateOnly ExamDate { get; set; }
    public decimal MaxScore { get; set; }
}