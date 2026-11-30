using LearningCenter.DAL.Data;
using LearningCenter.DAL.Entities;
using Microsoft.EntityFrameworkCore;

namespace LearningCenter.DAL.Repositories;

public class GradeRepository : IGradeRepository
{
    private readonly ApplicationDbContext _context;

    public GradeRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<Grade>> GetAllAsync()
    {
        return await _context.Grades
            .Include(g => g.Student)
            .Include(g => g.Exam)
            .ToListAsync();
    }

    public async Task<Grade?> GetByIdAsync(int id)
    {
        return await _context.Grades
            .Include(g => g.Student)
            .Include(g => g.Exam)
            .FirstOrDefaultAsync(g => g.Id == id);
    }

    public async Task<List<Grade>> GetByStudentIdAsync(int studentId)
    {
        return await _context.Grades
            .Include(g => g.Student)
            .Include(g => g.Exam)
            .Where(g => g.StudentId == studentId)
            .ToListAsync();
    }

    public async Task<List<Grade>> GetByExamIdAsync(int examId)
    {
        return await _context.Grades
            .Include(g => g.Student)
            .Include(g => g.Exam)
            .Where(g => g.ExamId == examId)
            .ToListAsync();
    }

    public async Task<bool> ExistsAsync(int studentId, int examId)
    {
        return await _context.Grades
            .AnyAsync(g => g.StudentId == studentId && g.ExamId == examId);
    }

    public async Task<Grade> AddAsync(Grade grade)
    {
        _context.Grades.Add(grade);
        await _context.SaveChangesAsync();
        return (await GetByIdAsync(grade.Id))!;
    }

    public async Task UpdateAsync(Grade grade)
    {
        _context.Entry(grade).State = EntityState.Modified;
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(Grade grade)
    {
        _context.Grades.Remove(grade);
        await _context.SaveChangesAsync();
    }
}