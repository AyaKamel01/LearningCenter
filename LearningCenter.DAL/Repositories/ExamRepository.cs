using LearningCenter.DAL.Data;
using LearningCenter.DAL.Entities;
using Microsoft.EntityFrameworkCore;

namespace LearningCenter.DAL.Repositories;

public class ExamRepository : IExamRepository
{
    private readonly ApplicationDbContext _context;

    public ExamRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<Exam>> GetAllAsync()
    {
        return await _context.Exams
            .Include(e => e.Group)
            .ToListAsync();
    }

    public async Task<Exam?> GetByIdAsync(int id)
    {
        return await _context.Exams
            .Include(e => e.Group)
            .FirstOrDefaultAsync(e => e.Id == id);
    }

    public async Task<Exam> AddAsync(Exam exam)
    {
        _context.Exams.Add(exam);
        await _context.SaveChangesAsync();
        return (await GetByIdAsync(exam.Id))!;
    }

    public async Task UpdateAsync(Exam exam)
    {
        _context.Entry(exam).State = EntityState.Modified;
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(Exam exam)
    {
        _context.Exams.Remove(exam);
        await _context.SaveChangesAsync();
    }
}