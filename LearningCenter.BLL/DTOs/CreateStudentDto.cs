using System.ComponentModel.DataAnnotations;

namespace LearningCenter.BLL.DTOs;

public class CreateStudentDto
{
    [Required, MaxLength(100)]
    public string FullName { get; set; } = "";

    [MaxLength(20)]
    public string? Phone { get; set; }

    [MaxLength(20)]
    public string? ParentPhone { get; set; }
}