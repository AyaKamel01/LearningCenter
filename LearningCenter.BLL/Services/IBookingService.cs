using LearningCenter.BLL.DTOs;

namespace LearningCenter.BLL.Services;

public interface IBookingService
{
    Task<List<BookingDto>> GetAllAsync();
    Task<BookingDto?> GetByIdAsync(int id);
    Task<GroupSeatsDto?> GetGroupSeatsAsync(int groupId);
    Task<List<BookingDto>?> GetWaitingListAsync(int groupId);
    Task<CreateBookingResult> CreateAsync(CreateBookingDto dto);
    Task<bool> UpdateAsync(int id, UpdateBookingDto dto);
    Task<bool> DeleteAsync(int id);
    Task<BookingDto?> ConfirmAsync(int id);
    Task<BookingDto?> CancelAsync(int id);
}