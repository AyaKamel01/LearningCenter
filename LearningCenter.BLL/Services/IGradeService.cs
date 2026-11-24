using LearningCenter.BLL.DTOs;

namespace LearningCenter.BLL.Services;

public interface IGradeService
{
    Task<List<GradeDto>> GetAllAsync();
    Task<GradeDto?> GetByIdAsync(int id);
    Task<GradeResult> CreateAsync(CreateGradeDto dto);
    Task<GradeStatus> UpdateAsync(int id, UpdateGradeDto dto);
    Task<bool> DeleteAsync(int id);
}