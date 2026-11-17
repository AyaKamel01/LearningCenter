namespace LearningCenter.BLL.DTOs;

public class BookingDto
{
    public int Id { get; set; }
    public int StudentId { get; set; }
    public string StudentName { get; set; } = "";
    public int GroupId { get; set; }
    public string GroupName { get; set; } = "";
    public DateTime BookingDate { get; set; }
    public bool IsActive { get; set; }
    public string Status { get; set; } = "";
}