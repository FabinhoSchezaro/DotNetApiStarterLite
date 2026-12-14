using Domain.Entities;

namespace Application.Abstractions.Security;

public interface IJwtProvider
{
    string GenerateToken(User user);
}
