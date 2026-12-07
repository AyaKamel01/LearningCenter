using LearningCenter.BLL.DTOs;
using LearningCenter.BLL.Services;
using LearningCenter.DAL.Entities;
using LearningCenter.DAL.Repositories;
using Moq;
using Xunit;

namespace LearningCenter.Tests;

public class GroupServiceTests
{
    private readonly Mock<IGroupRepository> _groupRepo = new();
    private readonly Mock<ITeacherRepository> _teacherRepo = new();
    private readonly Mock<ISubjectRepository> _subjectRepo = new();

    private GroupService CreateService() =>
        new GroupService(_groupRepo.Object, _teacherRepo.Object, _subjectRepo.Object);

    private void SetupTeacherAndSubject()
    {
        _teacherRepo.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(new Teacher { Id = 1, FullName = "Mr. Ali" });
        _subjectRepo.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(new Subject { Id = 1, Name = "Math" });
    }

    [Fact]
    public async Task CreateAsync_MissingTeacher_ReturnsTeacherNotFound()
    {
        _teacherRepo.Setup(r => r.GetByIdAsync(999)).ReturnsAsync((Teacher?)null);

        var result = await CreateService().CreateAsync(
            new CreateGroupDto { Name = "Group A", TeacherId = 999, SubjectId = 1 });

        Assert.Equal(GroupStatus.TeacherNotFound, result.Status);
        _groupRepo.Verify(r => r.AddAsync(It.IsAny<Group>()), Times.Never);
    }

    [Fact]
    public async Task CreateAsync_MissingSubject_ReturnsSubjectNotFound()
    {
        SetupTeacherAndSubject();
        _subjectRepo.Setup(r => r.GetByIdAsync(999)).ReturnsAsync((Subject?)null);

        var result = await CreateService().CreateAsync(
            new CreateGroupDto { Name = "Group A", TeacherId = 1, SubjectId = 999 });

        Assert.Equal(GroupStatus.SubjectNotFound, result.Status);
        _groupRepo.Verify(r => r.AddAsync(It.IsAny<Group>()), Times.Never);
    }

    [Fact]
    public async Task CreateAsync_ValidRequest_ReturnsSuccess()
    {
        SetupTeacherAndSubject();
        _groupRepo.Setup(r => r.AddAsync(It.IsAny<Group>()))
            .ReturnsAsync((Group g) => { g.Id = 1; return g; });

        var result = await CreateService().CreateAsync(
            new CreateGroupDto { Name = "Group A", TeacherId = 1, SubjectId = 1 });

        Assert.Equal(GroupStatus.Success, result.Status);
        Assert.Equal("Group A", result.Group!.Name);
    }

    [Fact]
    public async Task UpdateAsync_MissingGroup_ReturnsNotFound()
    {
        _groupRepo.Setup(r => r.GetByIdAsync(1)).ReturnsAsync((Group?)null);

        var status = await CreateService().UpdateAsync(1,
            new UpdateGroupDto { Name = "New", TeacherId = 1, SubjectId = 1 });

        Assert.Equal(GroupStatus.NotFound, status);
    }

    [Fact]
    public async Task UpdateAsync_MissingTeacher_ReturnsTeacherNotFound()
    {
        _groupRepo.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(new Group { Id = 1, Name = "Group A" });
        _teacherRepo.Setup(r => r.GetByIdAsync(999)).ReturnsAsync((Teacher?)null);

        var status = await CreateService().UpdateAsync(1,
            new UpdateGroupDto { Name = "New", TeacherId = 999, SubjectId = 1 });

        Assert.Equal(GroupStatus.TeacherNotFound, status);
        _groupRepo.Verify(r => r.UpdateAsync(It.IsAny<Group>()), Times.Never);
    }

    [Fact]
    public async Task UpdateAsync_ValidRequest_UpdatesGroup()
    {
        SetupTeacherAndSubject();
        var group = new Group { Id = 1, Name = "Group A" };
        _groupRepo.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(group);

        var status = await CreateService().UpdateAsync(1,
            new UpdateGroupDto { Name = "Group B", TeacherId = 1, SubjectId = 1 });

        Assert.Equal(GroupStatus.Success, status);
        Assert.Equal("Group B", group.Name);
        _groupRepo.Verify(r => r.UpdateAsync(group), Times.Once);
    }
}