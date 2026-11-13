using LearningCenter.BLL.DTOs;
using LearningCenter.DAL.Entities;
using LearningCenter.DAL.Repositories;

namespace LearningCenter.BLL.Services;

public class TeacherService : ITeacherService
{
    private readonly ITeacherRepository _repository;

    public TeacherService(ITeacherRepository repository)
    {
        _repository = repository;
    }

    public async Task<List<TeacherDto>> GetAllAsync()
    {
        var teachers = await _repository.GetAllAsync();
        return teachers.Select(ToDto).ToList();
    }

    public async Task<TeacherDto?> GetByIdAsync(int id)
    {
        var teacher = await _repository.GetByIdAsync(id);
        return teacher is null ? null : ToDto(teacher);
    }

    public async Task<TeacherDto> CreateAsync(CreateTeacherDto dto)
    {
        var teacher = new Teacher
        {
            FullName = dto.FullName,
            Phone = dto.Phone,
            Specialization = dto.Specialization
        };

        var created = await _repository.AddAsync(teacher);
        return ToDto(created);
    }

    public async Task<bool> UpdateAsync(int id, UpdateTeacherDto dto)
    {
        var teacher = await _repository.GetByIdAsync(id);
        if (teacher is null) return false;

        teacher.FullName = dto.FullName;
        teacher.Phone = dto.Phone;
        teacher.Specialization = dto.Specialization;

        await _repository.UpdateAsync(teacher);
        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var teacher = await _repository.GetByIdAsync(id);
        if (teacher is null) return false;

        await _repository.DeleteAsync(teacher);
        return true;
    }

    private static TeacherDto ToDto(Teacher teacher)
    {
        return new TeacherDto
        {
            Id = teacher.Id,
            FullName = teacher.FullName,
            Phone = teacher.Phone,
            Specialization = teacher.Specialization,
            CreatedAt = teacher.CreatedAt
        };
    }
}