namespace LearningCenter.DAL.Entities;

public class Group
{
    public int Id { get; set; }
    public string Name { get; set; } = "";

    public int TeacherId { get; set; }
    public Teacher Teacher { get; set; } = null!;

    public int SubjectId { get; set; }
    public Subject Subject { get; set; } = null!;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}