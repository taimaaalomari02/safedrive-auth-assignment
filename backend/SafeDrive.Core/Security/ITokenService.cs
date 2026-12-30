using SafeDrive.Core.Entities;

namespace SafeDrive.Core.Security
{
    public interface ITokenService
    {
        (string Token, DateTime ExpiresAt) CreateToken (User user);
    }
}
