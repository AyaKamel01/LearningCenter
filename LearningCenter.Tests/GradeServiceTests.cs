using LearningCenter.BLL.DTOs;
using LearningCenter.BLL.Services;
using LearningCenter.DAL.Entities;
using LearningCenter.DAL.Repositories;
using Moq;
using Xunit;

namespace LearningCenter.Tests;

public class GradeServiceTests
{
    private readonly Mock<IGradeRepository> _gradeRepo = new();
    private readonly Mock<IStudentRepository> _studentRepo = new();
    private readonly Mock<IExamRepository> _examRepo = new();

    private GradeService CreateService() =>
        new GradeService(_gradeRepo.Object, _studentRepo.Object, _examRepo.Object);

    private void SetupStudentAndExam(decimal maxScore = 50)
    {
        _studentRepo.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(new Student { Id = 1, FullName = "Ahmed" });
        _examRepo.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(new Exam { Id = 1, Title = "Midterm", MaxScore = maxScore });
        _gradeRepo.Setup(r => r.ExistsAsync(1, 1)).ReturnsAsync(false);
    }

    [Fact]
    public async Task CreateAsync_NegativeScore_ReturnsInvalidScore()
    {
        var result = await CreateService().CreateAsync(new CreateGradeDto { StudentId = 1, ExamId = 1, Score = -5 });

        Assert.Equal(GradeStatus.InvalidScore, result.Status);
        _gradeRepo.Verify(r => r.AddAsync(It.IsAny<Grade>()), Times.Never);
    }

    [Fact]
    public async Task CreateAsync_ScoreAboveMax_ReturnsScoreExceedsMax()
    {
        SetupStudentAndExam(maxScore: 50);

        var result = await CreateService().CreateAsync(new CreateGradeDto { StudentId = 1, ExamId = 1, Score = 60 });

        Assert.Equal(GradeStatus.ScoreExceedsMax, result.Status);
        _gradeRepo.Verify(r => r.AddAsync(It.IsAny<Grade>()), Times.Never);
    }

    [Fact]
    public async Task CreateAsync_AlreadyGraded_ReturnsAlreadyGraded()
    {
        SetupStudentAndExam();
        _gradeRepo.Setup(r => r.ExistsAsync(1, 1)).ReturnsAsync(true);

        var result = await CreateService().CreateAsync(new CreateGradeDto { StudentId = 1, ExamId = 1, Score = 45 });

        Assert.Equal(GradeStatus.AlreadyGraded, result.Status);
        _gradeRepo.Verify(r => r.AddAsync(It.IsAny<Grade>()), Times.Never);
    }

    [Fact]
    public async Task CreateAsync_ValidScore_ReturnsSuccess()
    {
        SetupStudentAndExam();
        var student = new Student { Id = 1, FullName = "Ahmed" };
        var exam = new Exam { Id = 1, Title = "Midterm", MaxScore = 50 };

        _gradeRepo.Setup(r => r.AddAsync(It.IsAny<Grade>()))
            .ReturnsAsync((Grade g) =>
            {
                g.Student = student;
                g.Exam = exam;
                return g;
            });

        var result = await CreateService().CreateAsync(new CreateGradeDto { StudentId = 1, ExamId = 1, Score = 45 });

        Assert.Equal(GradeStatus.Success, result.Status);
        Assert.NotNull(result.Grade);
    }

    [Fact]
    public async Task GetStudentAverageAsync_TwoGrades_ReturnsAverage()
    {
        _gradeRepo.Setup(r => r.GetByStudentIdAsync(1)).ReturnsAsync(new List<Grade>
        {
            new() { Score = 40 },
            new() { Score = 45 }
        });

        var average = await CreateService().GetStudentAverageAsync(1);

        Assert.Equal(42.5m, average);
    }
}