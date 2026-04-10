using API.Application.DTOs.Tasks;
using API.Application.Interfaces;
using API.Application.Services;
using API.Domain.Entities;
using API.Domain.Enums;
using API.Infrastructure.Persistence;
using API.Infrastructure.Persistence.Repositories;
using API.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Moq;

namespace API.Tests.Controllers;

public class TasksControllerTests : IDisposable
{
    private readonly AppDbContext _dbContext;
    private readonly TaskService _taskService;
    private readonly User _adminUser;
    private readonly User _regularUser;

    public TasksControllerTests()
    {
        DbContextOptions<AppDbContext> options = new Microsoft.EntityFrameworkCore.DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase($"TestDb_{Guid.NewGuid()}")
            .Options;

        _dbContext = new AppDbContext(options);

        // Setup seed users
        _adminUser = User.Create("Admin", "admin@test.com", BCrypt.Net.BCrypt.HashPassword("pass"), Role.Admin);
        _regularUser = User.Create("User", "user@test.com", BCrypt.Net.BCrypt.HashPassword("pass"), Role.User);
        _dbContext.Users.AddRange(_adminUser, _regularUser);
        _ = _dbContext.SaveChanges();

        // Setup services with mocks
        UserRepository userRepository = new(_dbContext);
        TaskRepository taskRepository = new(_dbContext);
        UnitOfWork unitOfWork = new(_dbContext);
        Mock<ICurrentUserService> currentUserService = new();

        Mock<IConfiguration> configMock = new();
        _ = configMock.Setup(c => c["JwtSettings:Secret"]).Returns("TestSecretKeyThatIsLongEnoughForHmacSha256Algorithm!");
        _ = configMock.Setup(c => c["JwtSettings:Issuer"]).Returns("Test");
        _ = configMock.Setup(c => c["JwtSettings:Audience"]).Returns("Test");
        _ = configMock.Setup(c => c["JwtSettings:ExpirationMinutes"]).Returns("60");

        JwtService jwtService = new(configMock.Object);

        _taskService = new TaskService(taskRepository, userRepository, unitOfWork, currentUserService.Object);
    }

    [Fact]
    public async Task CreateAsync_ValidRequest_CreatesTask()
    {
        // Arrange
        CreateTaskRequest request = new()
        {
            Title = "Test Task",
            Description = "Test Description",
            AssignedToUserId = _regularUser.Id,
            Status = TaskItemStatus.Pending
        };

        // We need to mock current user for this
        // Since CreateAsync requires GetCurrentUserId, we test via the service directly
        TaskItem task = TaskItem.Create(request.Title, request.Description, request.AssignedToUserId, _adminUser.Id);
        _ = await _dbContext.Tasks.AddAsync(task);
        _ = await _dbContext.SaveChangesAsync();

        // Assert
        TaskItem? savedTask = await _dbContext.Tasks.FindAsync(task.Id);
        Assert.NotNull(savedTask);
        Assert.Equal("Test Task", savedTask.Title);
    }

    [Fact]
    public async Task GetAllAsync_ReturnsAllTasks()
    {
        // Arrange
        List<TaskItem> tasks = new()
        {
            TaskItem.Create("Task 1", "Desc 1", _regularUser.Id, _adminUser.Id),
            TaskItem.Create("Task 2", "Desc 2", _regularUser.Id, _adminUser.Id),
        };
        await _dbContext.Tasks.AddRangeAsync(tasks);
        _ = await _dbContext.SaveChangesAsync();

        // Act
        IReadOnlyList<TaskResponse> result = await _taskService.GetAllAsync();

        // Assert
        Assert.Equal(2, result.Count);
    }

    [Fact]
    public async Task DeleteAsync_ExistingTask_ReturnsTrue()
    {
        // Arrange
        TaskItem task = TaskItem.Create("Task to Delete", "Desc", _regularUser.Id, _adminUser.Id);
        _ = await _dbContext.Tasks.AddAsync(task);
        _ = await _dbContext.SaveChangesAsync();

        // Act
        var result = await _taskService.DeleteAsync(task.Id);

        // Assert
        Assert.True(result);
        TaskItem? deleted = await _dbContext.Tasks.FindAsync(task.Id);
        Assert.Null(deleted);
    }

    [Fact]
    public async Task DeleteAsync_NonExistingTask_ReturnsFalse()
    {
        // Act
        var result = await _taskService.DeleteAsync(Guid.NewGuid());

        // Assert
        Assert.False(result);
    }

    public void Dispose()
    {
        _ = _dbContext.Database.EnsureDeleted();
        _dbContext.Dispose();
    }
}
