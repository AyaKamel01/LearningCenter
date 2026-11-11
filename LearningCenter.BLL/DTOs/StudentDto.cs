namespace LearningCenter.BLL.DTOs;

public class StudentDto
{
    public int Id { get; set; }
    public string FullName { get; set; } = "";
    public string? Phone { get; set; }
    public string? ParentPhone { get; set; }
    public DateTime CreatedAt { get; set; }
}