using LearningCenter.DAL.Data;
using LearningCenter.DAL.Entities;
using Microsoft.EntityFrameworkCore;

namespace LearningCenter.DAL.Repositories;

public class GroupRepository : IGroupRepository
{
	private readonly ApplicationDbContext _context;

	public GroupRepository(ApplicationDbContext context)
	{
		_context = context;
	}

	public async Task<List<Group>> GetAllAsync()
	{
		return await _context.Groups
			.Include(g => g.Teacher)
			.Include(g => g.Subject)
			.ToListAsync();
	}

	public async Task<Group?> GetByIdAsync(int id)
	{
		return await _context.Groups
			.Include(g => g.Teacher)
			.Include(g => g.Subject)
			.FirstOrDefaultAsync(g => g.Id == id);
	}

	public async Task<Group> AddAsync(Group group)
	{
		_context.Groups.Add(group);
		await _context.SaveChangesAsync();
		return group;
	}

	public async Task UpdateAsync(Group group)
	{
		_context.Groups.Update(group);
		await _context.SaveChangesAsync();
	}

	public async Task DeleteAsync(Group group)
	{
		_context.Groups.Remove(group);
		await _context.SaveChangesAsync();
	}
}
