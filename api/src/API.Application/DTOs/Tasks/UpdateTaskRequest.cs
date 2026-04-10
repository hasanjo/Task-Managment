using System.ComponentModel.DataAnnotations;
using API.Domain.Enums;

namespace API.Application.DTOs.Tasks;

public class UpdateTaskRequest
{
    public string? Title { get; set; }
    public string? Description { get; set; }
    public TaskItemStatus? Status { get; set; }
    public Guid? AssignedToUserId { get; set; }
}
