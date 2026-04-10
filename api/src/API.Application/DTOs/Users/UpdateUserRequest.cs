using System.ComponentModel.DataAnnotations;
using API.Domain.Enums;

namespace API.Application.DTOs.Users;

public class UpdateUserRequest
{
    [Required]
    public string Name { get; set; } = string.Empty;

    [Required, EmailAddress]
    public string Email { get; set; } = string.Empty;

    public string? Password { get; set; }

    public Role? Role { get; set; }
}
