using LearningCenter.BLL.DTOs;
using LearningCenter.DAL.Entities;
using LearningCenter.DAL.Repositories;

namespace LearningCenter.BLL.Services;

public class SubjectService : ISubjectService
{
	private readonly ISubjectRepository _repository;

	public SubjectService(ISubjectRepository repository)
	{
		_repository = repository;
	}

	public async Task<List<SubjectDto>> GetAllAsync()
	{
		var subjects = await _repository.GetAllAsync();
		return subjects.Select(ToDto).ToList();
	}

	public async Task<SubjectDto?> GetByIdAsync(int id)
	{
		var subject = await _repository.GetByIdAsync(id);
		return subject is null ? null : ToDto(subject);
	}

	public async Task<SubjectDto> CreateAsync(CreateSubjectDto dto)
	{
		var subject = new Subject
		{
			Name = dto.Name,
			Description = dto.Description
		};

		var created = await _repository.AddAsync(subject);
		return ToDto(created);
	}

	public async Task<bool> UpdateAsync(int id, UpdateSubjectDto dto)
	{
		var subject = await _repository.GetByIdAsync(id);
		if (subject is null) return false;

		subject.Name = dto.Name;
		subject.Description = dto.Description;

		await _repository.UpdateAsync(subject);
		return true;
	}

	public async Task<bool> DeleteAsync(int id)
	{
		var subject = await _repository.GetByIdAsync(id);
		if (subject is null) return false;

		await _repository.DeleteAsync(subject);
		return true;
	}

	private static SubjectDto ToDto(Subject subject)
	{
		return new SubjectDto
		{
			Id = subject.Id,
			Name = subject.Name,
			Description = subject.Description,
			CreatedAt = subject.CreatedAt
		};
	}
}