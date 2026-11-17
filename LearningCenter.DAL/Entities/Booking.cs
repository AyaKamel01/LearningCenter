namespace LearningCenter.DAL.Entities;

public class Booking
{
    public int Id { get; set; }

    public int StudentId { get; set; }
    public Student Student { get; set; } = null!;

    public int GroupId { get; set; }
    public Group Group { get; set; } = null!;

    public DateTime BookingDate { get; set; } = DateTime.UtcNow;
    public bool IsActive { get; set; } = true;
    public BookingStatus Status { get; set; } = BookingStatus.Pending;
}