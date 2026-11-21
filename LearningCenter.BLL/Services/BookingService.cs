using LearningCenter.BLL.DTOs;
using LearningCenter.DAL.Entities;
using LearningCenter.DAL.Repositories;

namespace LearningCenter.BLL.Services;

public class BookingService : IBookingService
{
    private const int MaxGroupCapacity = 30;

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

    public async Task<GroupSeatsDto?> GetGroupSeatsAsync(int groupId)
    {
        var group = await _groupRepository.GetByIdAsync(groupId);
        if (group is null) return null;

        var activeBookings = await _repository.CountActiveByGroupAsync(groupId);

        return new GroupSeatsDto
        {
            GroupId = group.Id,
            GroupName = group.Name,
            Capacity = MaxGroupCapacity,
            ActiveBookings = activeBookings,
            AvailableSeats = MaxGroupCapacity - activeBookings
        };
    }

    public async Task<List<BookingDto>?> GetWaitingListAsync(int groupId)
    {
        var group = await _groupRepository.GetByIdAsync(groupId);
        if (group is null) return null;

        var waiting = await _repository.GetWaitingByGroupAsync(groupId);
        return waiting.Select(ToDto).ToList();
    }

    public async Task<CreateBookingResult> CreateAsync(CreateBookingDto dto)
    {
        var student = await _studentRepository.GetByIdAsync(dto.StudentId);
        if (student is null)
            return new CreateBookingResult { Status = CreateBookingStatus.StudentNotFound };

        var group = await _groupRepository.GetByIdAsync(dto.GroupId);
        if (group is null)
            return new CreateBookingResult { Status = CreateBookingStatus.GroupNotFound };

        if (await _repository.ExistsActiveAsync(dto.StudentId, dto.GroupId))
            return new CreateBookingResult { Status = CreateBookingStatus.AlreadyBooked };

        if (await _repository.HasStudentScheduleConflictAsync(dto.StudentId, dto.GroupId))
            return new CreateBookingResult { Status = CreateBookingStatus.StudentScheduleConflict };

        // لو المجموعة مليانة، الحجز بيتسجل في قايمة الانتظار بدل ما يترفض
        var activeBookings = await _repository.CountActiveByGroupAsync(dto.GroupId);
        var isFull = activeBookings >= MaxGroupCapacity;

        var booking = new Booking
        {
            StudentId = dto.StudentId,
            GroupId = dto.GroupId,
            Status = isFull ? BookingStatus.Waiting : BookingStatus.Pending
        };

        var created = await _repository.AddAsync(booking);

        return new CreateBookingResult
        {
            Status = CreateBookingStatus.Created,
            Booking = ToDto(created)
        };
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

    public async Task<BookingDto?> ConfirmAsync(int id)
    {
        var booking = await _repository.GetByIdAsync(id);
        if (booking is null) return null;

        booking.Status = BookingStatus.Confirmed;

        await _repository.UpdateAsync(booking);
        return ToDto(booking);
    }

    public async Task<BookingDto?> CancelAsync(int id)
    {
        var booking = await _repository.GetByIdAsync(id);
        if (booking is null) return null;

        // هل الحجز ده كان واخد مقعد؟ (نشط ومش في الانتظار)
        var heldSeat = booking.IsActive && booking.Status != BookingStatus.Waiting;

        booking.Status = BookingStatus.Cancelled;
        booking.IsActive = false;

        await _repository.UpdateAsync(booking);

        // المقعد اتحرر: ننقل أول طالب في الانتظار
        if (heldSeat)
            await PromoteNextWaitingAsync(booking.GroupId);

        return ToDto(booking);
    }

    private async Task PromoteNextWaitingAsync(int groupId)
    {
        // نتأكد إن فيه مقعد فاضي فعلاً
        var activeBookings = await _repository.CountActiveByGroupAsync(groupId);
        if (activeBookings >= MaxGroupCapacity) return;

        // أول طالب في الانتظار (الأقدم)
        var waiting = await _repository.GetWaitingByGroupAsync(groupId);
        var next = waiting.FirstOrDefault();
        if (next is null) return;

        // تأكيد حجزه تلقائي
        next.Status = BookingStatus.Confirmed;
        await _repository.UpdateAsync(next);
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
            IsActive = booking.IsActive,
            Status = booking.Status.ToString()
        };
    }
}