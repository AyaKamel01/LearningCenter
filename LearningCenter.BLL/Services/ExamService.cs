using LearningCenter.BLL.DTOs;
using LearningCenter.DAL.Entities;
using LearningCenter.DAL.Repositories;

namespace LearningCenter.BLL.Services;

public class ExamService : IExamService
{
    private readonly IExamRepository _repository;
    private readonly IGroupRepository _groupRepository;

    public ExamService(
        IExamRepository repository,
        IGroupRepository groupRepository)
    {
        _repository = repository;
        _groupRepository = groupRepository;
    }

    public async Task<List<ExamDto>> GetAllAsync()
    {
        var exams = await _repository.GetAllAsync();
        return exams.Select(ToDto).ToList();
    }

    public async Task<ExamDto?> GetByIdAsync(int id)
    {
        var exam = await _repository.GetByIdAsync(id);
        return exam is null ? null : ToDto(exam);
    }

    public async Task<ExamDto?> CreateAsync(CreateExamDto dto)
    {
        var group = await _groupRepository.GetByIdAsync(dto.GroupId);
        if (group is null) return null;

        var exam = new Exam
        {
            Title = dto.Title,
            GroupId = dto.GroupId,
            ExamDate = dto.ExamDate,
            MaxScore = dto.MaxScore
        };

        var created = await _repository.AddAsync(exam);
        return ToDto(created);
    }

    public async Task<bool> UpdateAsync(int id, UpdateExamDto dto)
    {
        var exam = await _repository.GetByIdAsync(id);
        if (exam is null) return false;

        exam.Title = dto.Title;
        exam.ExamDate = dto.ExamDate;
        exam.MaxScore = dto.MaxScore;

        await _repository.UpdateAsync(exam);
        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var exam = await _repository.GetByIdAsync(id);
        if (exam is null) return false;

        await _repository.DeleteAsync(exam);
        return true;
    }

    private static ExamDto ToDto(Exam exam)
    {
        return new ExamDto
        {
            Id = exam.Id,
            Title = exam.Title,
            GroupId = exam.GroupId,
            GroupName = exam.Group.Name,
            ExamDate = exam.ExamDate,
            MaxScore = exam.MaxScore
        };
    }
}