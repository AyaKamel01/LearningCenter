using LearningCenter.BLL.DTOs;
using LearningCenter.BLL.Services;
using Microsoft.AspNetCore.Mvc;

namespace LearningCenter.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AttendancesController : ControllerBase
{
    private readonly IAttendanceService _service;

    public AttendancesController(IAttendanceService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<List<AttendanceDto>>> GetAll()
    {
        return Ok(await _service.GetAllAsync());
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<AttendanceDto>> GetById(int id)
    {
        var record = await _service.GetByIdAsync(id);
        if (record is null) return NotFound();
        return Ok(record);
    }

    [HttpGet("student/{studentId}")]
    public async Task<ActionResult<List<AttendanceDto>>> GetByStudent(int studentId)
    {
        var records = await _service.GetByStudentIdAsync(studentId);
        if (records is null) return NotFound("Student does not exist.");
        return Ok(records);
    }

    [HttpGet("student/{studentId}/percentage")]
    public async Task<ActionResult<AttendancePercentageDto>> GetPercentage(int studentId)
    {
        var result = await _service.GetPercentageAsync(studentId);
        if (result is null) return NotFound("Student does not exist.");
        return Ok(result);
    }

    [HttpPost]
    public async Task<ActionResult<AttendanceDto>> Create(CreateAttendanceDto dto)
    {
        var result = await _service.CreateAsync(dto);

        if (result.Status == CreateAttendanceStatus.StudentNotFound)
            return BadRequest("Student does not exist.");

        if (result.Status == CreateAttendanceStatus.GroupNotFound)
            return BadRequest("Group does not exist.");

        if (result.Status == CreateAttendanceStatus.AlreadyRecorded)
            return Conflict("Attendance for this student in this group on this date is already recorded.");

        return CreatedAtAction(nameof(GetById), new { id = result.Attendance!.Id }, result.Attendance);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, UpdateAttendanceDto dto)
    {
        var updated = await _service.UpdateAsync(id, dto);
        if (!updated) return NotFound();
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