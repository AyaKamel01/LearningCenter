using LearningCenter.BLL.DTOs;

namespace LearningCenter.BLL.Services;

public enum GroupStatus
{
    Success,
    NotFound,
    TeacherNotFound,
    SubjectNotFound
}

public class GroupResult
{
    public GroupStatus Status { get; set; }
    public GroupDto? Group { get; set; }
}