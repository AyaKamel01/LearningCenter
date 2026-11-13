using LearningCenter.DAL.Entities;

namespace LearningCenter.DAL.Repositories;

public interface IGroupRepository
{
	Task<List<Group>> GetAllAsync();
	Task<Group?> GetByIdAsync(int id);
	Task<Group> AddAsync(Group group);
	Task UpdateAsync(Group group);
	Task DeleteAsync(Group group);
}