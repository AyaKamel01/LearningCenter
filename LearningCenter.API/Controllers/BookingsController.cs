using LearningCenter.BLL.DTOs;
using LearningCenter.BLL.Services;
using Microsoft.AspNetCore.Mvc;

namespace LearningCenter.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BookingsController : ControllerBase
{
    private readonly IBookingService _service;

    public BookingsController(IBookingService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<List<BookingDto>>> GetAll()
    {
        return Ok(await _service.GetAllAsync());
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<BookingDto>> GetById(int id)
    {
        var booking = await _service.GetByIdAsync(id);
        if (booking is null) return NotFound();
        return Ok(booking);
    }

    [HttpGet("group/{groupId}/seats")]
    public async Task<ActionResult<GroupSeatsDto>> GetGroupSeats(int groupId)
    {
        var seats = await _service.GetGroupSeatsAsync(groupId);
        if (seats is null) return NotFound();
        return Ok(seats);
    }

    [HttpGet("group/{groupId}/waiting-list")]
    public async Task<ActionResult<List<BookingDto>>> GetWaitingList(int groupId)
    {
        var waiting = await _service.GetWaitingListAsync(groupId);
        if (waiting is null) return NotFound();
        return Ok(waiting);
    }

    [HttpPost]
    public async Task<ActionResult<BookingDto>> Create(CreateBookingDto dto)
    {
        var result = await _service.CreateAsync(dto);

        if (result.Status == CreateBookingStatus.StudentNotFound)
            return BadRequest("Student does not exist.");

        if (result.Status == CreateBookingStatus.GroupNotFound)
            return BadRequest("Group does not exist.");

        if (result.Status == CreateBookingStatus.AlreadyBooked)
            return Conflict("Student already has an active booking in this group.");

        if (result.Status == CreateBookingStatus.GroupFull)
            return Conflict("Group is full.");

        if (result.Status == CreateBookingStatus.StudentScheduleConflict)
            return Conflict("Student already has a class that overlaps with this group's schedule.");

        return CreatedAtAction(nameof(GetById), new { id = result.Booking!.Id }, result.Booking);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, UpdateBookingDto dto)
    {
        var updated = await _service.UpdateAsync(id, dto);
        if (!updated) return NotFound();
        return NoContent();
    }

    [HttpPut("{id}/confirm")]
    public async Task<ActionResult<BookingDto>> Confirm(int id)
    {
        var booking = await _service.ConfirmAsync(id);
        if (booking is null) return NotFound();
        return Ok(booking);
    }

    [HttpPut("{id}/cancel")]
    public async Task<ActionResult<BookingDto>> Cancel(int id)
    {
        var booking = await _service.CancelAsync(id);
        if (booking is null) return NotFound();
        return Ok(booking);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _service.DeleteAsync(id);
        if (!deleted) return NotFound();
        return NoContent();
    }
}