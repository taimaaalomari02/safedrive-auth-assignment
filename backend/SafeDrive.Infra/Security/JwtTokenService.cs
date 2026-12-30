using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using SafeDrive.Core.Entities;
using SafeDrive.Core.Security;

namespace SafeDrive.Infra.Security
{
    public class JwtTokenService(IOptions<JwtSettings> options) :ITokenService
    {
       public (string Token, DateTime ExpiresAt) CreateToken(User user)
        {
            var jwt = options.Value;
            var expiresAt = DateTime.UtcNow.AddHours(jwt.ExpiryInHours);
            var descriptor = new SecurityTokenDescriptor
            {
                Issuer = jwt.Issuer,
                Audience = jwt.Audience,
                Expires = expiresAt,
                Subject = new ClaimsIdentity(
                [
                        new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                        new Claim(ClaimTypes.Email, user.Email),
                        new Claim(ClaimTypes.Role,user.Role?.Name ?? string.Empty),
                        new Claim("MustChangePassword", user.MustChangePassword.ToString())
                ]),
                SigningCredentials = new SigningCredentials(
                    new SymmetricSecurityKey (Encoding.UTF8.GetBytes(jwt.Key)),SecurityAlgorithms.HmacSha256)
            };
            var tokenHandler = new JsonWebTokenHandler();
            var token = tokenHandler.CreateToken(descriptor);

            return (token, expiresAt);
        }
    }
}
