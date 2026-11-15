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
        return await _context.Bookings
            .CountAsync(b => b.GroupId == groupId && b.IsActive);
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