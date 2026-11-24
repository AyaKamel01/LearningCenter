using LearningCenter.DAL.Entities;

namespace LearningCenter.DAL.Repositories;

public interface IGradeRepository
{
    Task<List<Grade>> GetAllAsync();
    Task<Grade?> GetByIdAsync(int id);
    Task<bool> ExistsAsync(int studentId, int examId);
    Task<Grade> AddAsync(Grade grade);
    Task UpdateAsync(Grade grade);
    Task DeleteAsync(Grade grade);
}