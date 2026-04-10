namespace API.Application.Interfaces;

public interface ICurrentUserService
{
    Guid? GetCurrentUserId();
    string? GetCurrentUserRole();
}
