using LearningCenter.BLL.DTOs;

namespace LearningCenter.BLL.Services;

public interface IScheduleService
{
    Task<List<ScheduleDto>> GetAllAsync();
    Task<ScheduleDto?> GetByIdAsync(int id);
    Task<ScheduleSaveResult> CreateAsync(CreateScheduleDto dto);
    Task<ScheduleSaveResult> UpdateAsync(int id, UpdateScheduleDto dto);
    Task<bool> DeleteAsync(int id);
}