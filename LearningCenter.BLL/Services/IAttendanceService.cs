using LearningCenter.BLL.DTOs;

namespace LearningCenter.BLL.Services;

public interface IAttendanceService
{
    Task<List<AttendanceDto>> GetAllAsync();
    Task<AttendanceDto?> GetByIdAsync(int id);
    Task<List<AttendanceDto>?> GetByStudentIdAsync(int studentId);
    Task<AttendancePercentageDto?> GetPercentageAsync(int studentId);
    Task<CreateAttendanceResult> CreateAsync(CreateAttendanceDto dto);
    Task<bool> UpdateAsync(int id, UpdateAttendanceDto dto);
    Task<bool> DeleteAsync(int id);
}