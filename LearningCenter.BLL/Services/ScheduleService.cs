using LearningCenter.BLL.DTOs;
using LearningCenter.DAL.Entities;
using LearningCenter.DAL.Repositories;

namespace LearningCenter.BLL.Services;

public class ScheduleService : IScheduleService
{
    private readonly IScheduleRepository _repository;

    public ScheduleService(IScheduleRepository repository)
    {
        _repository = repository;
    }

    public async Task<List<ScheduleDto>> GetAllAsync()
    {
        var schedules = await _repository.GetAllAsync();
        return schedules.Select(ToDto).ToList();
    }

    public async Task<ScheduleDto?> GetByIdAsync(int id)
    {
        var schedule = await _repository.GetByIdAsync(id);
        return schedule is null ? null : ToDto(schedule);
    }

    public async Task<ScheduleDto> CreateAsync(CreateScheduleDto dto)
    {
        var schedule = new Schedule
        {
            GroupId = dto.GroupId,
            Day = dto.Day,
            StartTime = dto.StartTime,
            EndTime = dto.EndTime,
            Room = dto.Room
        };

        var created = await _repository.AddAsync(schedule);

        // جلب البيانات مرة أخرى لضمان تحميل اسم المجموعة في الـ Return
        var fullSchedule = await _repository.GetByIdAsync(created.Id);
        return ToDto(fullSchedule ?? created);
    }

    public async Task<bool> UpdateAsync(int id, UpdateScheduleDto dto)
    {
        var schedule = await _repository.GetByIdAsync(id);
        if (schedule is null) return false;

        schedule.GroupId = dto.GroupId;
        schedule.Day = dto.Day;
        schedule.StartTime = dto.StartTime;
        schedule.EndTime = dto.EndTime;
        schedule.Room = dto.Room;

        await _repository.UpdateAsync(schedule);
        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var schedule = await _repository.GetByIdAsync(id);
        if (schedule is null) return false;

        await _repository.DeleteAsync(schedule);
        return true;
    }

    private static ScheduleDto ToDto(Schedule schedule)
    {
        return new ScheduleDto
        {
            Id = schedule.Id,
            GroupId = schedule.GroupId,
            GroupName = schedule.Group?.Name ?? "",
            Day = schedule.Day,
            StartTime = schedule.StartTime,
            EndTime = schedule.EndTime,
            Room = schedule.Room
        };
    }
}