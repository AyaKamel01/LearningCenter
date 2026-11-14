using System.ComponentModel.DataAnnotations;

namespace LearningCenter.BLL.DTOs;

public class UpdateBookingDto
{
    [Range(1, int.MaxValue)]
    public int GroupId { get; set; }

    public bool IsActive { get; set; }
}