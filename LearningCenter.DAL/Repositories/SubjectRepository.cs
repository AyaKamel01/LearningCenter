using LearningCenter.DAL.Data;
using LearningCenter.DAL.Entities;
using Microsoft.EntityFrameworkCore;

namespace LearningCenter.DAL.Repositories;

public class SubjectRepository : ISubjectRepository
{
	private readonly ApplicationDbContext _context;

	public SubjectRepository(ApplicationDbContext context)
	{
		_context = context;
	}

	public async Task<List<Subject>> GetAllAsync()
	{
		return await _context.Subjects.ToListAsync();
	}

	public async Task<Subject?> GetByIdAsync(int id)
	{
		return await _context.Subjects.FindAsync(id);
	}

	public async Task<Subject> AddAsync(Subject subject)
	{
		_context.Subjects.Add(subject);
		await _context.SaveChangesAsync();
		return subject;
	}

	public async Task UpdateAsync(Subject subject)
	{
		_context.Subjects.Update(subject);
		await _context.SaveChangesAsync();
	}

	public async Task DeleteAsync(Subject subject)
	{
		_context.Subjects.Remove(subject);
		await _context.SaveChangesAsync();
	}
}