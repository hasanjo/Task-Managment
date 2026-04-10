using API.Domain.Common;
using API.Domain.Enums;

namespace API.Domain.Entities;

public class TaskItem : BaseEntity
{
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public TaskItemStatus Status { get; set; } = TaskItemStatus.Pending;

    public Guid AssignedToUserId { get; set; }
    public User AssignedToUser { get; set; } = null!;

    public Guid CreatedByUserId { get; set; }
    public User CreatedByUser { get; set; } = null!;

    public static TaskItem Create(string title, string? description, Guid assignedToUserId, Guid createdByUserId)
    {
        return new TaskItem
        {
            Title = title,
            Description = description,
            AssignedToUserId = assignedToUserId,
            CreatedByUserId = createdByUserId
        };
    }

    public void UpdateDetails(string title, string? description, TaskItemStatus status)
    {
        Title = title;
        Description = description;
        Status = status;
        UpdatedAt = DateTime.UtcNow;
    }

    public void UpdateStatus(TaskItemStatus status)
    {
        Status = status;
        UpdatedAt = DateTime.UtcNow;
    }
}
