using LearningCenter.BLL.DTOs;
using LearningCenter.DAL.Entities;
using LearningCenter.DAL.Repositories;

namespace LearningCenter.BLL.Services;

public class GradeService : IGradeService
{
    private readonly IGradeRepository _repository;
    private readonly IStudentRepository _studentRepository;
    private readonly IExamRepository _examRepository;

    public GradeService(
        IGradeRepository repository,
        IStudentRepository studentRepository,
        IExamRepository examRepository)
    {
        _repository = repository;
        _studentRepository = studentRepository;
        _examRepository = examRepository;
    }

    public async Task<List<GradeDto>> GetAllAsync()
    {
        var grades = await _repository.GetAllAsync();
        return grades.Select(ToDto).ToList();
    }

    public async Task<GradeDto?> GetByIdAsync(int id)
    {
        var grade = await _repository.GetByIdAsync(id);
        return grade is null ? null : ToDto(grade);
    }

    public async Task<List<GradeDto>?> GetStudentResultsAsync(int studentId)
    {
        var student = await _studentRepository.GetByIdAsync(studentId);
        if (student is null)
            return null;

        var grades = await _repository.GetByStudentIdAsync(studentId);
        return grades.Select(ToDto).ToList();
    }

    public async Task<decimal?> GetStudentAverageAsync(int studentId)
    {
        var grades = await _repository.GetByStudentIdAsync(studentId);
        if (grades.Count == 0)
            return null;

        var average = grades.Average(g => Convert.ToDecimal(g.Score));
        return Math.Round(average, 2);
    }

    public async Task<decimal?> GetExamAverageAsync(int examId)
    {
        var grades = await _repository.GetByExamIdAsync(examId);
        if (grades.Count == 0)
            return null;

        var average = grades.Average(g => Convert.ToDecimal(g.Score));
        return Math.Round(average, 2);
    }

    public async Task<GradeResult> CreateAsync(CreateGradeDto dto)
    {
        if (dto.Score < 0)
            return new GradeResult { Status = GradeStatus.InvalidScore };

        var student = await _studentRepository.GetByIdAsync(dto.StudentId);
        if (student is null)
            return new GradeResult { Status = GradeStatus.StudentNotFound };

        var exam = await _examRepository.GetByIdAsync(dto.ExamId);
        if (exam is null)
            return new GradeResult { Status = GradeStatus.ExamNotFound };

        // الطالب ليه درجة واحدة بس في كل امتحان
        if (await _repository.ExistsAsync(dto.StudentId, dto.ExamId))
            return new GradeResult { Status = GradeStatus.AlreadyGraded };

        // الدرجة لازم ماتزيدش عن الدرجة الكبرى للامتحان
        if (dto.Score > exam.MaxScore)
            return new GradeResult { Status = GradeStatus.ScoreExceedsMax };

        var grade = new Grade
        {
            StudentId = dto.StudentId,
            ExamId = dto.ExamId,
            Score = dto.Score,
            Notes = dto.Notes
        };

        var created = await _repository.AddAsync(grade);

        return new GradeResult
        {
            Status = GradeStatus.Success,
            Grade = ToDto(created)
        };
    }

    public async Task<GradeStatus> UpdateAsync(int id, UpdateGradeDto dto)
    {
        if (dto.Score < 0)
            return GradeStatus.InvalidScore;

        var grade = await _repository.GetByIdAsync(id);
        if (grade is null) return GradeStatus.NotFound;

        var exam = await _examRepository.GetByIdAsync(grade.ExamId);
        if (exam is null) return GradeStatus.ExamNotFound;

        if (dto.Score > exam.MaxScore)
            return GradeStatus.ScoreExceedsMax;

        grade.Score = dto.Score;
        grade.Notes = dto.Notes;

        await _repository.UpdateAsync(grade);
        return GradeStatus.Success;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var grade = await _repository.GetByIdAsync(id);
        if (grade is null) return false;

        await _repository.DeleteAsync(grade);
        return true;
    }

    private static GradeDto ToDto(Grade grade)
    {
        return new GradeDto
        {
            Id = grade.Id,
            StudentId = grade.StudentId,
            StudentName = grade.Student.FullName,
            ExamId = grade.ExamId,
            ExamTitle = grade.Exam.Title,
            MaxScore = grade.Exam.MaxScore,
            Score = grade.Score,
            Notes = grade.Notes
        };
    }
}