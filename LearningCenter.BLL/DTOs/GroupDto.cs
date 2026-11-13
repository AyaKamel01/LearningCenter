namespace LearningCenter.BLL.DTOs;

public class GroupDto
{
	public int Id { get; set; }
	public string Name { get; set; } = "";
	public int TeacherId { get; set; }
	public string TeacherName { get; set; } = ""; // لعرض اسم المدرس بوضوح
	public int SubjectId { get; set; }
	public string SubjectName { get; set; } = ""; // لعرض اسم المادة بوضوح
	public DateTime CreatedAt { get; set; }
}