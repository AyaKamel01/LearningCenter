using LearningCenter.BLL.DTOs;
using LearningCenter.DAL.Entities;
using LearningCenter.DAL.Repositories;

namespace LearningCenter.BLL.Services;

public class BookingService : IBookingService
{
    private readonly IBookingRepository _repository;
    private readonly IStudentRepository _studentRepository;
    private readonly IGroupRepository _groupRepository;

    public BookingService(
        IBookingRepository repository,
        IStudentRepository studentRepository,
        IGroupRepository groupRepository)
    {
        _repository = repository;
        _studentRepository = studentRepository;
        _groupRepository = groupRepository;
    }

    public async Task<List<BookingDto>> GetAllAsync()
    {
        var bookings = await _repository.GetAllAsync();
        return bookings.Select(ToDto).ToList();
    }

    public async Task<BookingDto?> GetByIdAsync(int id)
    {
        var booking = await _repository.GetByIdAsync(id);
        return booking is null ? null : ToDto(booking);
    }

    public async Task<BookingDto?> CreateAsync(CreateBookingDto dto)
    {
        var student = await _studentRepository.GetByIdAsync(dto.StudentId);
        if (student is null) return null;

        var group = await _groupRepository.GetByIdAsync(dto.GroupId);
        if (group is null) return null;

        var booking = new Booking
        {
            StudentId = dto.StudentId,
            GroupId = dto.GroupId
        };

        var created = await _repository.AddAsync(booking);
        return ToDto(created);
    }

    public async Task<bool> UpdateAsync(int id, UpdateBookingDto dto)
    {
        var booking = await _repository.GetByIdAsync(id);
        if (booking is null) return false;

        var group = await _groupRepository.GetByIdAsync(dto.GroupId);
        if (group is null) return false;

        booking.GroupId = dto.GroupId;
        booking.IsActive = dto.IsActive;

        await _repository.UpdateAsync(booking);
        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var booking = await _repository.GetByIdAsync(id);
        if (booking is null) return false;

        await _repository.DeleteAsync(booking);
        return true;
    }

    private static BookingDto ToDto(Booking booking)
    {
        return new BookingDto
        {
            Id = booking.Id,
            StudentId = booking.StudentId,
            StudentName = booking.Student.FullName,
            GroupId = booking.GroupId,
            GroupName = booking.Group.Name,
            BookingDate = booking.BookingDate,
            IsActive = booking.IsActive
        };
    }
}