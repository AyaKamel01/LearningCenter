using LearningCenter.BLL.DTOs;
using LearningCenter.DAL.Entities;
using LearningCenter.DAL.Repositories;

namespace LearningCenter.BLL.Services;

public class GroupService : IGroupService
{
    private readonly IGroupRepository _repository;

    public GroupService(IGroupRepository repository)
    {
        _repository = repository;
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

    public async Task<GroupDto> CreateAsync(CreateGroupDto dto)
    {
        var group = new Group
        {
            Name = dto.Name,
            TeacherId = dto.TeacherId,
            SubjectId = dto.SubjectId
        };

        var created = await _repository.AddAsync(group);

        // جلب البيانات مرة أخرى لضمان وجود الـ Teacher و Subject في الـ Return
        var fullGroup = await _repository.GetByIdAsync(created.Id);
        return ToDto(fullGroup ?? created);
    }

    public async Task<bool> UpdateAsync(int id, UpdateGroupDto dto)
    {
        var group = await _repository.GetByIdAsync(id);
        if (group is null) return false;

        group.Name = dto.Name;
        group.TeacherId = dto.TeacherId;
        group.SubjectId = dto.SubjectId;

        await _repository.UpdateAsync(group);
        return true;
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