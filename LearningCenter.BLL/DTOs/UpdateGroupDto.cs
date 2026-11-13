using System.ComponentModel.DataAnnotations;

namespace LearningCenter.BLL.DTOs;

public class UpdateGroupDto
{
	[Required]
	public string Name { get; set; } = "";

	[Required]
	public int TeacherId { get; set; }

	[Required]
	public int SubjectId { get; set; }
}