using LearningCenter.DAL.Entities;

namespace LearningCenter.DAL.Repositories;

public interface IBookingRepository
{
    Task<List<Booking>> GetAllAsync();
    Task<Booking?> GetByIdAsync(int id);
    Task<bool> ExistsActiveAsync(int studentId, int groupId);
    Task<int> CountActiveByGroupAsync(int groupId);
    Task<List<Booking>> GetWaitingByGroupAsync(int groupId);
    Task<bool> HasStudentScheduleConflictAsync(int studentId, int groupId);
    Task<Booking> AddAsync(Booking booking);
    Task UpdateAsync(Booking booking);
    Task DeleteAsync(Booking booking);
}