using System.ComponentModel.DataAnnotations;
using API.Domain.Enums;

namespace API.Application.DTOs.Tasks;

public class CreateTaskRequest
{
    [Required]
    public string Title { get; set; } = string.Empty;

    public string? Description { get; set; }

    [Required]
    public Guid AssignedToUserId { get; set; }

    public TaskItemStatus Status { get; set; } = TaskItemStatus.Pending;
}
