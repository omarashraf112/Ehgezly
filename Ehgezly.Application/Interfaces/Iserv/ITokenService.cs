using Ehgezly.Domain.Models;

namespace Ehgezly.Application.Interfaces.Iserv
{
    public interface ITokenService
    {
        (string Token, DateTime ExpiresAt) GenerateToken(ApplicationUser user, IList<string> roles);
    }
}