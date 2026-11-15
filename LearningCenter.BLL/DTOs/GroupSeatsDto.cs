namespace LearningCenter.BLL.DTOs;

public class GroupSeatsDto
{
    public int GroupId { get; set; }
    public string GroupName { get; set; } = "";
    public int Capacity { get; set; }
    public int ActiveBookings { get; set; }
    public int AvailableSeats { get; set; }
}