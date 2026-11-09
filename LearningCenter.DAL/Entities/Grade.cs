namespace LearningCenter.DAL.Entities;

public class Grade
{
    public int Id { get; set; }

    public int StudentId { get; set; }
    public Student Student { get; set; } = null!;

    public int ExamId { get; set; }
    public Exam Exam { get; set; } = null!;

    public decimal Score { get; set; }
    public string? Notes { get; set; }
}