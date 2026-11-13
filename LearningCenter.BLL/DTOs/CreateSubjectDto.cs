using System.ComponentModel.DataAnnotations;

namespace LearningCenter.BLL.DTOs;

public class CreateSubjectDto
{
	[Required]
	public string Name { get; set; } = "";
	public string? Description { get; set; }
}