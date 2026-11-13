using LearningCenter.BLL.DTOs;

namespace LearningCenter.BLL.Services;

public interface IScheduleService
{
    Task<List<ScheduleDto>> GetAllAsync();
    Task<ScheduleDto?> GetByIdAsync(int id);
    Task<ScheduleDto> CreateAsync(CreateScheduleDto dto);
    Task<bool> UpdateAsync(int id, UpdateScheduleDto dto);
    Task<bool> DeleteAsync(int id);
}