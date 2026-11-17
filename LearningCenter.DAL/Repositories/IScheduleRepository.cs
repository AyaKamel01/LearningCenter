using LearningCenter.DAL.Entities;

namespace LearningCenter.DAL.Repositories;

public interface IScheduleRepository
{
    Task<List<Schedule>> GetAllAsync();
    Task<Schedule?> GetByIdAsync(int id);
    Task<bool> HasTeacherConflictAsync(int teacherId, DayOfWeek day, TimeOnly startTime, TimeOnly endTime, int? excludeScheduleId = null);
    Task<Schedule> AddAsync(Schedule schedule);
    Task UpdateAsync(Schedule schedule);
    Task DeleteAsync(Schedule schedule);
}