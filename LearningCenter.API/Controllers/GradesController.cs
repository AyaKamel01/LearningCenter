using LearningCenter.BLL.DTOs;
using LearningCenter.BLL.Services;
using Microsoft.AspNetCore.Mvc;

namespace LearningCenter.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class GradesController : ControllerBase
{
    private readonly IGradeService _service;

    public GradesController(IGradeService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<List<GradeDto>>> GetAll()
    {
        return Ok(await _service.GetAllAsync());
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<GradeDto>> GetById(int id)
    {
        var grade = await _service.GetByIdAsync(id);
        if (grade is null) return NotFound();
        return Ok(grade);
    }

    [HttpPost]
    public async Task<ActionResult<GradeDto>> Create(CreateGradeDto dto)
    {
        var result = await _service.CreateAsync(dto);

        if (result.Status == GradeStatus.StudentNotFound)
            return BadRequest("Student does not exist.");

        if (result.Status == GradeStatus.ExamNotFound)
            return BadRequest("Exam does not exist.");

        if (result.Status == GradeStatus.AlreadyGraded)
            return Conflict("This student already has a grade for this exam.");

        if (result.Status == GradeStatus.ScoreExceedsMax)
            return BadRequest("Score cannot be greater than the exam's maximum score.");

        return CreatedAtAction(nameof(GetById), new { id = result.Grade!.Id }, result.Grade);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, UpdateGradeDto dto)
    {
        var status = await _service.UpdateAsync(id, dto);

        if (status == GradeStatus.NotFound)
            return NotFound();

        if (status == GradeStatus.ScoreExceedsMax)
            return BadRequest("Score cannot be greater than the exam's maximum score.");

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