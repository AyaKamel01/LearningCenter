using LearningCenter.DAL.Data;
using LearningCenter.DAL.Entities;
using Microsoft.EntityFrameworkCore;

namespace LearningCenter.DAL.Repositories;

public class BookingRepository : IBookingRepository
{
    private readonly ApplicationDbContext _context;

    public BookingRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<Booking>> GetAllAsync()
    {
        return await _context.Bookings
            .Include(b => b.Student)
            .Include(b => b.Group)
            .ToListAsync();
    }

    public async Task<Booking?> GetByIdAsync(int id)
    {
        return await _context.Bookings
            .Include(b => b.Student)
            .Include(b => b.Group)
            .FirstOrDefaultAsync(b => b.Id == id);
    }

    public async Task<bool> ExistsActiveAsync(int studentId, int groupId)
    {
        return await _context.Bookings
            .AnyAsync(b => b.StudentId == studentId
                        && b.GroupId == groupId
                        && b.IsActive);
    }

    public async Task<int> CountActiveByGroupAsync(int groupId)
    {
        // حجوزات الانتظار مش بتاخد مقعد
        return await _context.Bookings
            .CountAsync(b => b.GroupId == groupId
                          && b.IsActive
                          && b.Status != BookingStatus.Waiting);
    }

    public async Task<List<Booking>> GetWaitingByGroupAsync(int groupId)
    {
        // الأقدم أولاً (الأول في الدور)
        return await _context.Bookings
            .Include(b => b.Student)
            .Include(b => b.Group)
            .Where(b => b.GroupId == groupId
                     && b.IsActive
                     && b.Status == BookingStatus.Waiting)
            .OrderBy(b => b.BookingDate)
            .ThenBy(b => b.Id)
            .ToListAsync();
    }

    public async Task<bool> HasStudentScheduleConflictAsync(int studentId, int groupId)
    {
        // مواعيد المجموعة الجديدة
        var newSchedules = await _context.Schedules
            .Where(s => s.GroupId == groupId)
            .ToListAsync();

        if (newSchedules.Count == 0) return false;

        // مواعيد المجموعات اللي الطالب محجوز فيها حجز نشط (من غير حجوزات الانتظار)
        var studentSchedules = await _context.Schedules
            .Where(s => _context.Bookings.Any(b =>
                b.StudentId == studentId
                && b.IsActive
                && b.Status != BookingStatus.Waiting
                && b.GroupId == s.GroupId))
            .ToListAsync();

        // نفس اليوم + الوقتين متداخلين
        return newSchedules.Any(n => studentSchedules.Any(e =>
            e.Day == n.Day
            && e.StartTime < n.EndTime
            && e.EndTime > n.StartTime));
    }

    public async Task<Booking> AddAsync(Booking booking)
    {
        _context.Bookings.Add(booking);
        await _context.SaveChangesAsync();
        return (await GetByIdAsync(booking.Id))!;
    }

    public async Task UpdateAsync(Booking booking)
    {
        _context.Entry(booking).State = EntityState.Modified;
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(Booking booking)
    {
        _context.Bookings.Remove(booking);
        await _context.SaveChangesAsync();
    }
}