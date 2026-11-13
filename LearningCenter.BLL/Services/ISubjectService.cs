using LearningCenter.BLL.DTOs;

namespace LearningCenter.BLL.Services;

public interface ISubjectService
{
	Task<List<SubjectDto>> GetAllAsync();
	Task<SubjectDto?> GetByIdAsync(int id);
	Task<SubjectDto> CreateAsync(CreateSubjectDto dto);
	Task<bool> UpdateAsync(int id, UpdateSubjectDto dto);
	Task<bool> DeleteAsync(int id);
}