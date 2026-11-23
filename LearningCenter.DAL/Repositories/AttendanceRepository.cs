using LearningCenter.DAL.Data;
using LearningCenter.DAL.Entities;
using Microsoft.EntityFrameworkCore;

namespace LearningCenter.DAL.Repositories;

public class AttendanceRepository : IAttendanceRepository
{
    private readonly ApplicationDbContext _context;

    public AttendanceRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<Attendance>> GetAllAsync()
    {
        return await _context.Attendances
            .Include(a => a.Student)
            .Include(a => a.Group)
            .ToListAsync();
    }

    public async Task<Attendance?> GetByIdAsync(int id)
    {
        return await _context.Attendances
            .Include(a => a.Student)
            .Include(a => a.Group)
            .FirstOrDefaultAsync(a => a.Id == id);
    }

    public async Task<List<Attendance>> GetByStudentIdAsync(int studentId)
    {
        return await _context.Attendances
            .Include(a => a.Student)
            .Include(a => a.Group)
            .Where(a => a.StudentId == studentId)
            .OrderByDescending(a => a.Date)
            .ToListAsync();
    }

    public async Task<bool> ExistsAsync(int studentId, int groupId, DateOnly date)
    {
        return await _context.Attendances
            .AnyAsync(a => a.StudentId == studentId
                        && a.GroupId == groupId
                        && a.Date == date);
    }

    public async Task<Attendance> AddAsync(Attendance attendance)
    {
        _context.Attendances.Add(attendance);
        await _context.SaveChangesAsync();
        return (await GetByIdAsync(attendance.Id))!;
    }

    public async Task UpdateAsync(Attendance attendance)
    {
        _context.Entry(attendance).State = EntityState.Modified;
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(Attendance attendance)
    {
        _context.Attendances.Remove(attendance);
        await _context.SaveChangesAsync();
    }
}