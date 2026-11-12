using LearningCenter.BLL.DTOs;
using LearningCenter.DAL.Entities;
using LearningCenter.DAL.Repositories;

namespace LearningCenter.BLL.Services;

public class StudentService : IStudentService
{
    private readonly IStudentRepository _repository;

    public StudentService(IStudentRepository repository)
    {
        _repository = repository;
    }

    public async Task<List<StudentDto>> GetAllAsync()
    {
        var students = await _repository.GetAllAsync();
        return students.Select(ToDto).ToList();
    }

    public async Task<StudentDto?> GetByIdAsync(int id)
    {
        var student = await _repository.GetByIdAsync(id);
        return student is null ? null : ToDto(student);
    }

    public async Task<StudentDto> CreateAsync(CreateStudentDto dto)
    {
        var student = new Student
        {
            FullName = dto.FullName,
            Phone = dto.Phone,
            ParentPhone = dto.ParentPhone
        };

        var created = await _repository.AddAsync(student);
        return ToDto(created);
    }

    public async Task<bool> UpdateAsync(int id, UpdateStudentDto dto)
    {
        var student = await _repository.GetByIdAsync(id);
        if (student is null) return false;

        student.FullName = dto.FullName;
        student.Phone = dto.Phone;
        student.ParentPhone = dto.ParentPhone;

        await _repository.UpdateAsync(student);
        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var student = await _repository.GetByIdAsync(id);
        if (student is null) return false;

        await _repository.DeleteAsync(student);
        return true;
    }

    private static StudentDto ToDto(Student student)
    {
        return new StudentDto
        {
            Id = student.Id,
            FullName = student.FullName,
            Phone = student.Phone,
            ParentPhone = student.ParentPhone,
            CreatedAt = student.CreatedAt
        };
    }
}