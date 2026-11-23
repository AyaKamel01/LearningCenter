using LearningCenter.DAL.Entities;

namespace LearningCenter.DAL.Repositories;

public interface IAttendanceRepository
{
    Task<List<Attendance>> GetAllAsync();
    Task<Attendance?> GetByIdAsync(int id);
    Task<List<Attendance>> GetByStudentIdAsync(int studentId);
    Task<bool> ExistsAsync(int studentId, int groupId, DateOnly date);
    Task<Attendance> AddAsync(Attendance attendance);
    Task UpdateAsync(Attendance attendance);
    Task DeleteAsync(Attendance attendance);
}