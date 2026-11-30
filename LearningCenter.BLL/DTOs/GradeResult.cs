namespace LearningCenter.BLL.DTOs;

public enum GradeStatus
{
    Success,
    NotFound,
    StudentNotFound,
    ExamNotFound,
    AlreadyGraded,
    ScoreExceedsMax,
    InvalidScore
}

public class GradeResult
{
    public GradeStatus Status { get; set; }
    public GradeDto? Grade { get; set; }
}