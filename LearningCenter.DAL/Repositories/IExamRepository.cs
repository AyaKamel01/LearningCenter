using LearningCenter.DAL.Entities;

namespace LearningCenter.DAL.Repositories;

public interface IExamRepository
{
    Task<List<Exam>> GetAllAsync();
    Task<Exam?> GetByIdAsync(int id);
    Task<Exam> AddAsync(Exam exam);
    Task UpdateAsync(Exam exam);
    Task DeleteAsync(Exam exam);
}