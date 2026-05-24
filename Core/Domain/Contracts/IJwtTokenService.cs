using Domain.Entities;

namespace Domain.Contracts
{
    public interface IJwtTokenService
    {
        string GenerateToken(User user, IList<string> roles);
    }
}
