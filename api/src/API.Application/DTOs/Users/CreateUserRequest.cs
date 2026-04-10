using System.ComponentModel.DataAnnotations;
using API.Domain.Enums;

namespace API.Application.DTOs.Users;

public class CreateUserRequest
{
    [Required]
    public string Name { get; set; } = string.Empty;

    [Required, EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required, MinLength(6)]
    public string Password { get; set; } = string.Empty;

    public Role Role { get; set; } = Role.User;
}
