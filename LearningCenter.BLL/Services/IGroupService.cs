using LearningCenter.BLL.DTOs;

namespace LearningCenter.BLL.Services;

public interface IGroupService
{
    Task<List<GroupDto>> GetAllAsync();
    Task<GroupDto?> GetByIdAsync(int id);
    Task<GroupDto> CreateAsync(CreateGroupDto dto);
    Task<bool> UpdateAsync(int id, UpdateGroupDto dto);
    Task<bool> DeleteAsync(int id);
}