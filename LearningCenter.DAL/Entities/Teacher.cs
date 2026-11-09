namespace LearningCenter.DAL.Entities;

public class Teacher
{
    public int Id { get; set; }
    public string FullName { get; set; } = "";
    public string? Phone { get; set; }
    public string? Specialization { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}