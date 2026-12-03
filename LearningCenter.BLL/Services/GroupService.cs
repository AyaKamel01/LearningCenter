using LearningCenter.BLL.DTOs;
using LearningCenter.DAL.Entities;
using LearningCenter.DAL.Repositories;

namespace LearningCenter.BLL.Services;

public class GroupService : IGroupService
{
    private readonly IGroupRepository _repository;
    private readonly ITeacherRepository _teacherRepository;
    private readonly ISubjectRepository _subjectRepository;

    public GroupService(
        IGroupRepository repository,
        ITeacherRepository teacherRepository,
        ISubjectRepository subjectRepository)
    {
        _repository = repository;
        _teacherRepository = teacherRepository;
        _subjectRepository = subjectRepository;
    }

    public async Task<List<GroupDto>> GetAllAsync()
    {
        var groups = await _repository.GetAllAsync();
        return groups.Select(ToDto).ToList();
    }

    public async Task<GroupDto?> GetByIdAsync(int id)
    {
        var group = await _repository.GetByIdAsync(id);
        return group is null ? null : ToDto(group);
    }

    public async Task<GroupResult> CreateAsync(CreateGroupDto dto)
    {
        // لازم المدرس والمادة يكونوا موجودين قبل الحفظ
        var teacher = await _teacherRepository.GetByIdAsync(dto.TeacherId);
        if (teacher is null)
            return new GroupResult { Status = GroupStatus.TeacherNotFound };

        var subject = await _subjectRepository.GetByIdAsync(dto.SubjectId);
        if (subject is null)
            return new GroupResult { Status = GroupStatus.SubjectNotFound };

        var group = new Group
        {
            Name = dto.Name,
            TeacherId = dto.TeacherId,
            SubjectId = dto.SubjectId
        };

        var created = await _repository.AddAsync(group);

        // جلب البيانات مرة أخرى لضمان وجود الـ Teacher و Subject في الـ Return
        var fullGroup = await _repository.GetByIdAsync(created.Id);

        return new GroupResult
        {
            Status = GroupStatus.Success,
            Group = ToDto(fullGroup ?? created)
        };
    }

    public async Task<GroupStatus> UpdateAsync(int id, UpdateGroupDto dto)
    {
        var group = await _repository.GetByIdAsync(id);
        if (group is null) return GroupStatus.NotFound;

        var teacher = await _teacherRepository.GetByIdAsync(dto.TeacherId);
        if (teacher is null) return GroupStatus.TeacherNotFound;

        var subject = await _subjectRepository.GetByIdAsync(dto.SubjectId);
        if (subject is null) return GroupStatus.SubjectNotFound;

        group.Name = dto.Name;
        group.TeacherId = dto.TeacherId;
        group.SubjectId = dto.SubjectId;

        await _repository.UpdateAsync(group);
        return GroupStatus.Success;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var group = await _repository.GetByIdAsync(id);
        if (group is null) return false;

        await _repository.DeleteAsync(group);
        return true;
    }

    private static GroupDto ToDto(Group group)
    {
        return new GroupDto
        {
            Id = group.Id,
            Name = group.Name,
            TeacherId = group.TeacherId,
            TeacherName = group.Teacher?.FullName ?? "",
            SubjectId = group.SubjectId,
            SubjectName = group.Subject?.Name ?? "",
            CreatedAt = group.CreatedAt
        };
    }
}