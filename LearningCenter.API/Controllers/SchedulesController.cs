using LearningCenter.BLL.DTOs;
using LearningCenter.BLL.Services;
using Microsoft.AspNetCore.Mvc;

namespace LearningCenter.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SchedulesController : ControllerBase
{
    private readonly IScheduleService _service;

    public SchedulesController(IScheduleService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<List<ScheduleDto>>> GetAll()
    {
        return Ok(await _service.GetAllAsync());
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ScheduleDto>> GetById(int id)
    {
        var schedule = await _service.GetByIdAsync(id);
        if (schedule is null) return NotFound();
        return Ok(schedule);
    }

    [HttpPost]
    public async Task<ActionResult<ScheduleDto>> Create(CreateScheduleDto dto)
    {
        var result = await _service.CreateAsync(dto);

        if (result.Status == ScheduleSaveStatus.InvalidTime)
            return BadRequest("End time must be after start time.");

        if (result.Status == ScheduleSaveStatus.GroupNotFound)
            return BadRequest("Group does not exist.");

        if (result.Status == ScheduleSaveStatus.TeacherConflict)
            return Conflict("Teacher already has a schedule that overlaps with this time.");

        return CreatedAtAction(nameof(GetById), new { id = result.Schedule!.Id }, result.Schedule);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, UpdateScheduleDto dto)
    {
        var result = await _service.UpdateAsync(id, dto);

        if (result.Status == ScheduleSaveStatus.NotFound)
            return NotFound();

        if (result.Status == ScheduleSaveStatus.InvalidTime)
            return BadRequest("End time must be after start time.");

        if (result.Status == ScheduleSaveStatus.GroupNotFound)
            return BadRequest("Group does not exist.");

        if (result.Status == ScheduleSaveStatus.TeacherConflict)
            return Conflict("Teacher already has a schedule that overlaps with this time.");

        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _service.DeleteAsync(id);
        if (!deleted) return NotFound();
        return NoContent();
    }
}