using System.ComponentModel.DataAnnotations;

namespace LearningCenter.BLL.DTOs;

public class CreateBookingDto
{
    [Range(1, int.MaxValue)]
    public int StudentId { get; set; }

    [Range(1, int.MaxValue)]
    public int GroupId { get; set; }
}