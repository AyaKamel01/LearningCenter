using System.ComponentModel.DataAnnotations;

namespace LearningCenter.BLL.DTOs;

public class UpdateTeacherDto
{
    [Required]
    public string FullName { get; set; } = "";
    public string? Phone { get; set; }
    public string? Specialization { get; set; }
}