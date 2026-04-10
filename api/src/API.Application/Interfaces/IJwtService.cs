using API.Domain.Entities;

namespace API.Application.Interfaces;

public interface IJwtService
{
    string GenerateToken(User user);
}
