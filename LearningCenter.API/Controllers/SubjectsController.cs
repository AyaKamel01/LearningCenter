using LearningCenter.BLL.DTOs;
using LearningCenter.BLL.Services;
using Microsoft.AspNetCore.Mvc;

namespace LearningCenter.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SubjectsController : ControllerBase
{
	private readonly ISubjectService _service;

	public SubjectsController(ISubjectService service)
	{
		_service = service;
	}

	[HttpGet]
	public async Task<ActionResult<List<SubjectDto>>> GetAll()
	{
		return Ok(await _service.GetAllAsync());
	}

	[HttpGet("{id}")]
	public async Task<ActionResult<SubjectDto>> GetById(int id)
	{
		var subject = await _service.GetByIdAsync(id);
		if (subject is null) return NotFound();
		return Ok(subject);
	}

	[HttpPost]
	public async Task<ActionResult<SubjectDto>> Create(CreateSubjectDto dto)
	{
		var created = await _service.CreateAsync(dto);
		return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
	}

	[HttpPut("{id}")]
	public async Task<IActionResult> Update(int id, UpdateSubjectDto dto)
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