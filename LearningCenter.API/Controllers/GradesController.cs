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

    [HttpGet("student/{studentId:int}")]
    public async Task<ActionResult<List<GradeDto>>> GetStudentResults(int studentId)
    {
        var results = await _service.GetStudentResultsAsync(studentId);
        if (results is null)
            return NotFound($"Student {studentId} does not exist.");

        return Ok(results);
    }

    [HttpGet("average/student/{studentId:int}")]
    public async Task<IActionResult> GetStudentAverage(int studentId)
    {
        var average = await _service.GetStudentAverageAsync(studentId);
        if (average is null)
            return NotFound($"No grades found for student {studentId}.");

        return Ok(new { studentId, averageGrade = average });
    }

    [HttpGet("average/exam/{examId:int}")]
    public async Task<IActionResult> GetExamAverage(int examId)
    {
        var average = await _service.GetExamAverageAsync(examId);
        if (average is null)
            return NotFound($"No grades found for exam {examId}.");

        return Ok(new { examId, averageGrade = average });
    }

    [HttpPost]
    public async Task<ActionResult<GradeDto>> Create(CreateGradeDto dto)
    {
        var result = await _service.CreateAsync(dto);

        return result.Status switch
        {
            GradeStatus.Success => CreatedAtAction(nameof(GetById), new { id = result.Grade!.Id }, result.Grade),
            GradeStatus.StudentNotFound => BadRequest("Student does not exist."),
            GradeStatus.ExamNotFound => BadRequest("Exam does not exist."),
            GradeStatus.AlreadyGraded => Conflict("Student already has a grade for this exam."),
            GradeStatus.ScoreExceedsMax => BadRequest("Score cannot exceed exam maximum score."),
            GradeStatus.InvalidScore => BadRequest("Score cannot be negative."),
            _ => BadRequest("Unable to create grade.")
        };
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, UpdateGradeDto dto)
    {
        var status = await _service.UpdateAsync(id, dto);

        return status switch
        {
            GradeStatus.Success => NoContent(),
            GradeStatus.NotFound => NotFound(),
            GradeStatus.ScoreExceedsMax => BadRequest("Score cannot exceed exam maximum score."),
            GradeStatus.InvalidScore => BadRequest("Score cannot be negative."),
            _ => BadRequest("Unable to update grade.")
        };
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _service.DeleteAsync(id);
        if (!deleted) return NotFound();
        return NoContent();
    }
}