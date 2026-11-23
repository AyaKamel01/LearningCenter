namespace LearningCenter.BLL.DTOs;

public class AttendancePercentageDto
{
    public int StudentId { get; set; }
    public string StudentName { get; set; } = "";
    public int TotalSessions { get; set; }
    public int PresentCount { get; set; }
    public int AbsentCount { get; set; }
    public double Percentage { get; set; }
}