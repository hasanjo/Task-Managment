using API.Application.DTOs.Tasks;
using API.Application.Interfaces;
using API.Domain.Entities;
using API.Domain.Enums;

namespace API.Application.Services;

public class TaskService : ITaskService
{
    private readonly ITaskRepository _taskRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUserService;

    public TaskService(
        ITaskRepository taskRepository,
        IUserRepository @object,
        IUnitOfWork unitOfWork,
        ICurrentUserService currentUserService)
    {
        _taskRepository = taskRepository;
        _unitOfWork = unitOfWork;
        _currentUserService = currentUserService;
    }

    public async Task<IReadOnlyList<TaskResponse>> GetAllAsync(CancellationToken ct = default)
    {
        var tasks = await _taskRepository.GetAllAsync(ct);
        return tasks.Select(MapToResponse).ToList();
    }

    public async Task<IReadOnlyList<TaskResponse>> GetMyTasksAsync(CancellationToken ct = default)
    {
        var userId = _currentUserService.GetCurrentUserId()
            ?? throw new UnauthorizedAccessException();

        var tasks = await _taskRepository.GetByUserIdAsync(userId, ct);
        return tasks.Select(MapToResponse).ToList();
    }

    public async Task<TaskResponse?> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        var task = await _taskRepository.GetByIdAsync(id, ct);
        if (task == null) return null;

        var role = _currentUserService.GetCurrentUserRole();
        var userId = _currentUserService.GetCurrentUserId();

        if (role != Role.Admin.ToString() && task.AssignedToUserId != userId)
        {
            throw new UnauthorizedAccessException("You can only view tasks assigned to you");
        }

        return MapToResponse(task);
    }

    public async Task<TaskResponse> CreateAsync(CreateTaskRequest request, CancellationToken ct = default)
    {
        var currentUserId = _currentUserService.GetCurrentUserId()
            ?? throw new UnauthorizedAccessException();

        var task = TaskItem.Create(request.Title, request.Description, request.AssignedToUserId, currentUserId);
        task.Status = request.Status;

        await _taskRepository.AddAsync(task, ct);
        await _unitOfWork.SaveChangesAsync(ct);

        return MapToResponse(task);
    }

    public async Task<TaskResponse?> UpdateAsync(Guid id, UpdateTaskRequest request, CancellationToken ct = default)
    {
        var task = await _taskRepository.GetByIdAsync(id, ct);
        if (task == null) return null;

        var role = _currentUserService.GetCurrentUserRole();
        var userId = _currentUserService.GetCurrentUserId();

        if (role == Role.Admin.ToString())
        {
            if (request.Title != null) task.Title = request.Title;
            if (request.Description != null) task.Description = request.Description;
            if (request.Status.HasValue) task.UpdateStatus(request.Status.Value);
            if (request.AssignedToUserId.HasValue) task.AssignedToUserId = request.AssignedToUserId.Value;
            task.UpdatedAt = DateTime.UtcNow;
        }
        else
        {
            if (task.AssignedToUserId != userId)
            {
                throw new UnauthorizedAccessException("You can only update tasks assigned to you");
            }

            if (request.Status.HasValue)
            {
                task.UpdateStatus(request.Status.Value);
            }
            else
            {
                throw new InvalidOperationException("Users can only update the task status");
            }
        }

        await _taskRepository.UpdateAsync(task, ct);
        await _unitOfWork.SaveChangesAsync(ct);

        return MapToResponse(task);
    }

    public async Task<bool> DeleteAsync(Guid id, CancellationToken ct = default)
    {
        var task = await _taskRepository.GetByIdAsync(id, ct);
        if (task == null) return false;

        await _taskRepository.DeleteAsync(task, ct);
        await _unitOfWork.SaveChangesAsync(ct);

        return true;
    }

    private static TaskResponse MapToResponse(TaskItem task)
    {
        return new TaskResponse
        {
            Id = task.Id,
            Title = task.Title,
            Description = task.Description,
            Status = task.Status,
            AssignedToUserId = task.AssignedToUserId,
            AssignedToUserName = task.AssignedToUser?.Name ?? "Unknown",
            CreatedByUserId = task.CreatedByUserId,
            CreatedByUserName = task.CreatedByUser?.Name ?? "Unknown",
            CreatedAt = task.CreatedAt,
            UpdatedAt = task.UpdatedAt
        };
    }
}
