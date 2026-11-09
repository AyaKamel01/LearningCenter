namespace LearningCenter.DAL.Entities;

public class Exam
{
    public int Id { get; set; }
    public string Title { get; set; } = "";

    public int GroupId { get; set; }
    public Group Group { get; set; } = null!;

    public DateOnly ExamDate { get; set; }
    public decimal MaxScore { get; set; }
}