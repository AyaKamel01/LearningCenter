using LearningCenter.BLL.DTOs;

namespace LearningCenter.BLL.Services;

public interface IGroupService
{
    Task<List<GroupDto>> GetAllAsync();
    Task<GroupDto?> GetByIdAsync(int id);
    Task<GroupResult> CreateAsync(CreateGroupDto dto);
    Task<GroupStatus> UpdateAsync(int id, UpdateGroupDto dto);
    Task<bool> DeleteAsync(int id);
}