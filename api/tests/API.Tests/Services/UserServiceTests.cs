using API.Application.DTOs.Users;
using API.Application.Interfaces;
using API.Application.Services;
using API.Domain.Entities;
using API.Domain.Enums;
using Moq;

namespace API.Tests.Services;

public class UserServiceTests
{
    private readonly Mock<IUserRepository> _userRepositoryMock;
    private readonly Mock<IUnitOfWork> _unitOfWorkMock;
    private readonly UserService _userService;

    public UserServiceTests()
    {
        _userRepositoryMock = new Mock<IUserRepository>();
        _unitOfWorkMock = new Mock<IUnitOfWork>();
        _userService = new UserService(_userRepositoryMock.Object, _unitOfWorkMock.Object);
    }

    [Fact]
    public async Task GetAllAsync_ReturnsAllUsers()
    {
        List<User> users =
        [
            User.Create("Admin", "admin@test.com", "hash", Role.Admin),
            User.Create("User", "user@test.com", "hash", Role.User),
        ];

        _ = _userRepositoryMock.Setup(r => r.GetAllAsync(default)).ReturnsAsync(users);

        IReadOnlyList<UserResponse> result = await _userService.GetAllAsync();

        Assert.Equal(2, result.Count);
    }

    [Fact]
    public async Task GetByIdAsync_ExistingUser_ReturnsUser()
    {
        User user = User.Create("Test", "test@test.com", "hash");
        _ = _userRepositoryMock.Setup(r => r.GetByIdAsync(user.Id, default)).ReturnsAsync(user);

        UserResponse? result = await _userService.GetByIdAsync(user.Id);

        Assert.NotNull(result);
        Assert.Equal("Test", result.Name);
    }

    [Fact]
    public async Task GetByIdAsync_NonExistingUser_ReturnsNull()
    {
        _ = _userRepositoryMock.Setup(r => r.GetByIdAsync(It.IsAny<Guid>(), default))
            .ReturnsAsync((User?)null);

        UserResponse? result = await _userService.GetByIdAsync(Guid.NewGuid());

        Assert.Null(result);
    }

    [Fact]
    public async Task CreateAsync_ValidRequest_CreatesUser()
    {
        _ = _userRepositoryMock.Setup(r => r.EmailExistsAsync("new@test.com", default)).ReturnsAsync(false);

        CreateUserRequest request = new()
        {
            Name = "New User",
            Email = "new@test.com",
            Password = "Password123",
            Role = Role.User
        };

        UserResponse result = await _userService.CreateAsync(request);

        Assert.Equal("New User", result.Name);
        Assert.Equal("new@test.com", result.Email);
        Assert.Equal(Role.User, result.Role);
        _userRepositoryMock.Verify(r => r.AddAsync(It.IsAny<User>(), default), Times.Once);
        _unitOfWorkMock.Verify(u => u.SaveChangesAsync(default), Times.Once);
    }

    [Fact]
    public async Task CreateAsync_DuplicateEmail_ThrowsInvalidOperationException()
    {
        _ = _userRepositoryMock.Setup(r => r.EmailExistsAsync("existing@test.com", default)).ReturnsAsync(true);

        CreateUserRequest request = new()
        {
            Name = "User",
            Email = "existing@test.com",
            Password = "Password123"
        };

        _ = await Assert.ThrowsAsync<InvalidOperationException>(() => _userService.CreateAsync(request));
        _userRepositoryMock.Verify(r => r.AddAsync(It.IsAny<User>(), default), Times.Never);
    }

    [Fact]
    public async Task UpdateAsync_ExistingUser_UpdatesNameAndEmail()
    {
        User user = User.Create("Old Name", "old@test.com", "oldhash");
        _ = _userRepositoryMock.Setup(r => r.GetByIdAsync(user.Id, default)).ReturnsAsync(user);

        UpdateUserRequest request = new()
        {
            Name = "New Name",
            Email = "new@test.com"
        };

        UserResponse? result = await _userService.UpdateAsync(user.Id, request);

        Assert.NotNull(result);
        Assert.Equal("New Name", result.Name);
        Assert.Equal("new@test.com", result.Email);
        _unitOfWorkMock.Verify(u => u.SaveChangesAsync(default), Times.Once);
    }

    [Fact]
    public async Task UpdateAsync_WithPassword_UpdatesPasswordHash()
    {
        var originalHash = "originalhash";
        User user = User.Create("User", "user@test.com", originalHash);
        _ = _userRepositoryMock.Setup(r => r.GetByIdAsync(user.Id, default)).ReturnsAsync(user);

        UpdateUserRequest request = new()
        {
            Name = "User",
            Email = "user@test.com",
            Password = "NewPassword123"
        };

        _ = await _userService.UpdateAsync(user.Id, request);

        Assert.NotEqual(originalHash, user.PasswordHash);
        Assert.True(BCrypt.Net.BCrypt.Verify("NewPassword123", user.PasswordHash));
    }

    [Fact]
    public async Task UpdateAsync_EmptyPassword_KeepsExistingPassword()
    {
        var originalHash = "originalhash";
        User user = User.Create("User", "user@test.com", originalHash);
        _ = _userRepositoryMock.Setup(r => r.GetByIdAsync(user.Id, default)).ReturnsAsync(user);

        UpdateUserRequest request = new()
        {
            Name = "User",
            Email = "user@test.com",
            Password = ""
        };

        _ = await _userService.UpdateAsync(user.Id, request);

        Assert.Equal(originalHash, user.PasswordHash);
    }

    [Fact]
    public async Task UpdateAsync_NullPassword_KeepsExistingPassword()
    {
        var originalHash = "originalhash";
        User user = User.Create("User", "user@test.com", originalHash);
        _ = _userRepositoryMock.Setup(r => r.GetByIdAsync(user.Id, default)).ReturnsAsync(user);

        UpdateUserRequest request = new()
        {
            Name = "User",
            Email = "user@test.com",
            Password = null
        };

        _ = await _userService.UpdateAsync(user.Id, request);

        Assert.Equal(originalHash, user.PasswordHash);
    }

    [Fact]
    public async Task UpdateAsync_WithRole_UpdatesRole()
    {
        User user = User.Create("User", "user@test.com", "hash", Role.User);
        _ = _userRepositoryMock.Setup(r => r.GetByIdAsync(user.Id, default)).ReturnsAsync(user);

        UpdateUserRequest request = new()
        {
            Name = "User",
            Email = "user@test.com",
            Role = Role.Admin
        };

        _ = await _userService.UpdateAsync(user.Id, request);

        Assert.Equal(Role.Admin, user.Role);
    }

    [Fact]
    public async Task UpdateAsync_NullRole_KeepsExistingRole()
    {
        User user = User.Create("Admin", "admin@test.com", "hash", Role.Admin);
        _ = _userRepositoryMock.Setup(r => r.GetByIdAsync(user.Id, default)).ReturnsAsync(user);

        UpdateUserRequest request = new()
        {
            Name = "Admin",
            Email = "admin@test.com",
            Role = null
        };

        _ = await _userService.UpdateAsync(user.Id, request);

        Assert.Equal(Role.Admin, user.Role);
    }

    [Fact]
    public async Task DeleteAsync_ExistingUser_ReturnsTrue()
    {
        User user = User.Create("User", "user@test.com", "hash");
        _ = _userRepositoryMock.Setup(r => r.GetByIdAsync(user.Id, default)).ReturnsAsync(user);

        var result = await _userService.DeleteAsync(user.Id);

        Assert.True(result);
        _userRepositoryMock.Verify(r => r.DeleteAsync(user, default), Times.Once);
    }

    [Fact]
    public async Task DeleteAsync_NonExistingUser_ReturnsFalse()
    {
        _ = _userRepositoryMock.Setup(r => r.GetByIdAsync(It.IsAny<Guid>(), default))
            .ReturnsAsync((User?)null);

        var result = await _userService.DeleteAsync(Guid.NewGuid());

        Assert.False(result);
    }
}
