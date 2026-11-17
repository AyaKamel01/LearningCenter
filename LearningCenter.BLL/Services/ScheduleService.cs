using LearningCenter.BLL.DTOs;
using LearningCenter.DAL.Entities;
using LearningCenter.DAL.Repositories;

namespace LearningCenter.BLL.Services;

public class ScheduleService : IScheduleService
{
    private readonly IScheduleRepository _repository;
    private readonly IGroupRepository _groupRepository;

    public ScheduleService(IScheduleRepository repository, IGroupRepository groupRepository)
    {
        _repository = repository;
        _groupRepository = groupRepository;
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

    public async Task<ScheduleSaveResult> CreateAsync(CreateScheduleDto dto)
    {
        if (dto.EndTime <= dto.StartTime)
            return new ScheduleSaveResult { Status = ScheduleSaveStatus.InvalidTime };

        var group = await _groupRepository.GetByIdAsync(dto.GroupId);
        if (group is null)
            return new ScheduleSaveResult { Status = ScheduleSaveStatus.GroupNotFound };

        if (await _repository.HasTeacherConflictAsync(group.TeacherId, dto.Day, dto.StartTime, dto.EndTime))
            return new ScheduleSaveResult { Status = ScheduleSaveStatus.TeacherConflict };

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

        return new ScheduleSaveResult
        {
            Status = ScheduleSaveStatus.Success,
            Schedule = ToDto(fullSchedule ?? created)
        };
    }

    public async Task<ScheduleSaveResult> UpdateAsync(int id, UpdateScheduleDto dto)
    {
        var schedule = await _repository.GetByIdAsync(id);
        if (schedule is null)
            return new ScheduleSaveResult { Status = ScheduleSaveStatus.NotFound };

        if (dto.EndTime <= dto.StartTime)
            return new ScheduleSaveResult { Status = ScheduleSaveStatus.InvalidTime };

        var group = await _groupRepository.GetByIdAsync(dto.GroupId);
        if (group is null)
            return new ScheduleSaveResult { Status = ScheduleSaveStatus.GroupNotFound };

        if (await _repository.HasTeacherConflictAsync(group.TeacherId, dto.Day, dto.StartTime, dto.EndTime, id))
            return new ScheduleSaveResult { Status = ScheduleSaveStatus.TeacherConflict };

        schedule.GroupId = dto.GroupId;
        schedule.Day = dto.Day;
        schedule.StartTime = dto.StartTime;
        schedule.EndTime = dto.EndTime;
        schedule.Room = dto.Room;

        await _repository.UpdateAsync(schedule);

        return new ScheduleSaveResult { Status = ScheduleSaveStatus.Success };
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