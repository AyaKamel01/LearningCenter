using LearningCenter.BLL.DTOs;

namespace LearningCenter.BLL.Services;

public interface IGradeService
{
    Task<List<GradeDto>> GetAllAsync();
    Task<GradeDto?> GetByIdAsync(int id);
    Task<List<GradeDto>?> GetStudentResultsAsync(int studentId);
    Task<decimal?> GetStudentAverageAsync(int studentId);
    Task<decimal?> GetExamAverageAsync(int examId);
    Task<GradeResult> CreateAsync(CreateGradeDto dto);
    Task<GradeStatus> UpdateAsync(int id, UpdateGradeDto dto);
    Task<bool> DeleteAsync(int id);
}