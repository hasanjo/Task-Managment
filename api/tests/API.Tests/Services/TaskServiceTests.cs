using API.Application.DTOs.Tasks;
using API.Application.Interfaces;
using API.Application.Services;
using API.Domain.Entities;
using API.Domain.Enums;
using Moq;

namespace API.Tests.Services;

public class TaskServiceTests
{
    private readonly Mock<ITaskRepository> _taskRepositoryMock;
    private readonly Mock<IUserRepository> _userRepositoryMock;
    private readonly Mock<IUnitOfWork> _unitOfWorkMock;
    private readonly Mock<ICurrentUserService> _currentUserServiceMock;
    private readonly TaskService _taskService;

    public TaskServiceTests()
    {
        _taskRepositoryMock = new Mock<ITaskRepository>();
        _userRepositoryMock = new Mock<IUserRepository>();
        _unitOfWorkMock = new Mock<IUnitOfWork>();
        _currentUserServiceMock = new Mock<ICurrentUserService>();

        _taskService = new TaskService(
            _taskRepositoryMock.Object,
            _userRepositoryMock.Object,
            _unitOfWorkMock.Object,
            _currentUserServiceMock.Object
        );
    }

    [Fact]
    public async Task GetAllAsync_ReturnsAllTasks()
    {
        // Arrange
        User adminUser = User.Create("Admin", "admin@test.com", "hash", Role.Admin);
        User regularUser = User.Create("User", "user@test.com", "hash", Role.User);
        List<TaskItem> tasks =
        [
            TaskItem.Create("Task 1", "Desc 1", regularUser.Id, adminUser.Id),
            TaskItem.Create("Task 2", "Desc 2", regularUser.Id, adminUser.Id),
        ];

        _ = _taskRepositoryMock.Setup(r => r.GetAllAsync(default)).ReturnsAsync(tasks);
        _ = _userRepositoryMock.Setup(r => r.GetByIdAsync(It.IsAny<Guid>(), default))
            .ReturnsAsync((Guid id, CancellationToken _) => id == adminUser.Id ? adminUser : regularUser);

        // Act
        IReadOnlyList<TaskResponse> result = await _taskService.GetAllAsync();

        // Assert
        Assert.Equal(2, result.Count);
    }

    [Fact]
    public async Task CreateAsync_AsAdmin_CreatesTaskSuccessfully()
    {
        // Arrange
        User adminUser = User.Create("Admin", "admin@test.com", "hash", Role.Admin);
        User regularUser = User.Create("User", "user@test.com", "hash", Role.User);

        _ = _currentUserServiceMock.Setup(s => s.GetCurrentUserId()).Returns(adminUser.Id);
        _ = _userRepositoryMock.Setup(r => r.GetByIdAsync(It.IsAny<Guid>(), default))
            .ReturnsAsync((Guid id, CancellationToken _) => id == adminUser.Id ? adminUser : regularUser);

        CreateTaskRequest request = new()
        {
            Title = "New Task",
            Description = "Test description",
            AssignedToUserId = regularUser.Id
        };

        // Act
        TaskResponse result = await _taskService.CreateAsync(request);

        // Assert
        Assert.Equal("New Task", result.Title);
        Assert.Equal("Test description", result.Description);
        _taskRepositoryMock.Verify(r => r.AddAsync(It.IsAny<TaskItem>(), default), Times.Once);
        _unitOfWorkMock.Verify(u => u.SaveChangesAsync(default), Times.Once);
    }

    [Fact]
    public async Task UpdateAsync_AsRegularUser_CanOnlyUpdateStatusOfAssignedTask()
    {
        // Arrange
        User regularUser = User.Create("User", "user@test.com", "hash", Role.User);
        TaskItem task = TaskItem.Create("Task 1", "Desc", regularUser.Id, regularUser.Id);

        _ = _currentUserServiceMock.Setup(s => s.GetCurrentUserId()).Returns(regularUser.Id);
        _ = _currentUserServiceMock.Setup(s => s.GetCurrentUserRole()).Returns(Role.User.ToString());
        _ = _taskRepositoryMock.Setup(r => r.GetByIdAsync(task.Id, default)).ReturnsAsync(task);
        _ = _userRepositoryMock.Setup(r => r.GetByIdAsync(regularUser.Id, default)).ReturnsAsync(regularUser);

        UpdateTaskRequest request = new() { Status = TaskItemStatus.Completed };

        // Act
        TaskResponse? result = await _taskService.UpdateAsync(task.Id, request);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(TaskItemStatus.Completed, result.Status);
    }

    [Fact]
    public async Task UpdateAsync_AsRegularUser_ThrowsWhenUpdatingOtherUsersTask()
    {
        // Arrange
        User regularUser = User.Create("User", "user@test.com", "hash", Role.User);
        User otherUser = User.Create("Other", "other@test.com", "hash", Role.User);
        TaskItem task = TaskItem.Create("Task 1", "Desc", otherUser.Id, otherUser.Id);

        _ = _currentUserServiceMock.Setup(s => s.GetCurrentUserId()).Returns(regularUser.Id);
        _ = _currentUserServiceMock.Setup(s => s.GetCurrentUserRole()).Returns(Role.User.ToString());
        _ = _taskRepositoryMock.Setup(r => r.GetByIdAsync(task.Id, default)).ReturnsAsync(task);

        UpdateTaskRequest request = new() { Status = TaskItemStatus.Completed };

        // Act & Assert
        _ = await Assert.ThrowsAsync<UnauthorizedAccessException>(
            () => _taskService.UpdateAsync(task.Id, request));
    }

    [Fact]
    public async Task GetByIdAsync_AsRegularUser_CanOnlyViewOwnTasks()
    {
        // Arrange
        User regularUser = User.Create("User", "user@test.com", "hash", Role.User);
        User otherUser = User.Create("Other", "other@test.com", "hash", Role.User);
        TaskItem task = TaskItem.Create("Task 1", "Desc", otherUser.Id, otherUser.Id);

        _ = _currentUserServiceMock.Setup(s => s.GetCurrentUserId()).Returns(regularUser.Id);
        _ = _currentUserServiceMock.Setup(s => s.GetCurrentUserRole()).Returns(Role.User.ToString());
        _ = _taskRepositoryMock.Setup(r => r.GetByIdAsync(task.Id, default)).ReturnsAsync(task);

        // Act & Assert
        _ = await Assert.ThrowsAsync<UnauthorizedAccessException>(
            () => _taskService.GetByIdAsync(task.Id));
    }

    [Fact]
    public async Task DeleteAsync_WhenTaskExists_ReturnsTrue()
    {
        // Arrange
        TaskItem task = TaskItem.Create("Task 1", "Desc", Guid.NewGuid(), Guid.NewGuid());
        _ = _taskRepositoryMock.Setup(r => r.GetByIdAsync(task.Id, default)).ReturnsAsync(task);

        // Act
        var result = await _taskService.DeleteAsync(task.Id);

        // Assert
        Assert.True(result);
        _taskRepositoryMock.Verify(r => r.DeleteAsync(task, default), Times.Once);
        _unitOfWorkMock.Verify(u => u.SaveChangesAsync(default), Times.Once);
    }

    [Fact]
    public async Task DeleteAsync_WhenTaskNotFound_ReturnsFalse()
    {
        // Arrange
        _ = _taskRepositoryMock.Setup(r => r.GetByIdAsync(It.IsAny<Guid>(), default))
            .ReturnsAsync((TaskItem?)null);

        // Act
        var result = await _taskService.DeleteAsync(Guid.NewGuid());

        // Assert
        Assert.False(result);
    }
}
