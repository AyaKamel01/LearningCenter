using LearningCenter.BLL.DTOs;
using LearningCenter.DAL.Entities;
using LearningCenter.DAL.Repositories;

namespace LearningCenter.BLL.Services;

public class AttendanceService : IAttendanceService
{
    private readonly IAttendanceRepository _repository;
    private readonly IStudentRepository _studentRepository;
    private readonly IGroupRepository _groupRepository;

    public AttendanceService(
        IAttendanceRepository repository,
        IStudentRepository studentRepository,
        IGroupRepository groupRepository)
    {
        _repository = repository;
        _studentRepository = studentRepository;
        _groupRepository = groupRepository;
    }

    public async Task<List<AttendanceDto>> GetAllAsync()
    {
        var records = await _repository.GetAllAsync();
        return records.Select(ToDto).ToList();
    }

    public async Task<AttendanceDto?> GetByIdAsync(int id)
    {
        var record = await _repository.GetByIdAsync(id);
        return record is null ? null : ToDto(record);
    }

    public async Task<List<AttendanceDto>?> GetByStudentIdAsync(int studentId)
    {
        var student = await _studentRepository.GetByIdAsync(studentId);
        if (student is null) return null;

        var records = await _repository.GetByStudentIdAsync(studentId);
        return records.Select(ToDto).ToList();
    }

    public async Task<AttendancePercentageDto?> GetPercentageAsync(int studentId)
    {
        var student = await _studentRepository.GetByIdAsync(studentId);
        if (student is null) return null;

        var records = await _repository.GetByStudentIdAsync(studentId);

        var total = records.Count;
        var present = records.Count(a => a.IsPresent);

        return new AttendancePercentageDto
        {
            StudentId = studentId,
            StudentName = student.FullName,
            TotalSessions = total,
            PresentCount = present,
            AbsentCount = total - present,
            Percentage = total == 0 ? 0 : Math.Round(present * 100.0 / total, 2)
        };
    }

    public async Task<CreateAttendanceResult> CreateAsync(CreateAttendanceDto dto)
    {
        var student = await _studentRepository.GetByIdAsync(dto.StudentId);
        if (student is null)
            return new CreateAttendanceResult { Status = CreateAttendanceStatus.StudentNotFound };

        var group = await _groupRepository.GetByIdAsync(dto.GroupId);
        if (group is null)
            return new CreateAttendanceResult { Status = CreateAttendanceStatus.GroupNotFound };

        // نفس الطالب في نفس المجموعة ونفس اليوم يتسجل مرة واحدة بس
        if (await _repository.ExistsAsync(dto.StudentId, dto.GroupId, dto.Date))
            return new CreateAttendanceResult { Status = CreateAttendanceStatus.AlreadyRecorded };

        var attendance = new Attendance
        {
            StudentId = dto.StudentId,
            GroupId = dto.GroupId,
            Date = dto.Date,
            IsPresent = dto.IsPresent,
            Notes = dto.Notes
        };

        var created = await _repository.AddAsync(attendance);

        return new CreateAttendanceResult
        {
            Status = CreateAttendanceStatus.Created,
            Attendance = ToDto(created)
        };
    }

    public async Task<bool> UpdateAsync(int id, UpdateAttendanceDto dto)
    {
        var record = await _repository.GetByIdAsync(id);
        if (record is null) return false;

        record.IsPresent = dto.IsPresent;
        record.Notes = dto.Notes;

        await _repository.UpdateAsync(record);
        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var record = await _repository.GetByIdAsync(id);
        if (record is null) return false;

        await _repository.DeleteAsync(record);
        return true;
    }

    private static AttendanceDto ToDto(Attendance attendance)
    {
        return new AttendanceDto
        {
            Id = attendance.Id,
            StudentId = attendance.StudentId,
            StudentName = attendance.Student.FullName,
            GroupId = attendance.GroupId,
            GroupName = attendance.Group.Name,
            Date = attendance.Date,
            IsPresent = attendance.IsPresent,
            Notes = attendance.Notes
        };
    }
}