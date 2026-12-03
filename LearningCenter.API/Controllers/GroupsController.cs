using LearningCenter.BLL.DTOs;
using LearningCenter.BLL.Services;
using Microsoft.AspNetCore.Mvc;

namespace LearningCenter.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class GroupsController : ControllerBase
{
    private readonly IGroupService _service;

    public GroupsController(IGroupService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<List<GroupDto>>> GetAll()
    {
        return Ok(await _service.GetAllAsync());
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<GroupDto>> GetById(int id)
    {
        var group = await _service.GetByIdAsync(id);
        if (group is null) return NotFound();
        return Ok(group);
    }

    [HttpPost]
    public async Task<ActionResult<GroupDto>> Create(CreateGroupDto dto)
    {
        var result = await _service.CreateAsync(dto);

        switch (result.Status)
        {
            case GroupStatus.TeacherNotFound:
                return BadRequest($"Teacher {dto.TeacherId} does not exist.");
            case GroupStatus.SubjectNotFound:
                return BadRequest($"Subject {dto.SubjectId} does not exist.");
        }

        return CreatedAtAction(nameof(GetById), new { id = result.Group!.Id }, result.Group);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, UpdateGroupDto dto)
    {
        var status = await _service.UpdateAsync(id, dto);

        switch (status)
        {
            case GroupStatus.NotFound:
                return NotFound();
            case GroupStatus.TeacherNotFound:
                return BadRequest($"Teacher {dto.TeacherId} does not exist.");
            case GroupStatus.SubjectNotFound:
                return BadRequest($"Subject {dto.SubjectId} does not exist.");
        }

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