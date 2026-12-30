using SafeDrive.Core.Security;

namespace SafeDrive.Infra.Security
{
    public class BcryptPasswordHasher :IPasswordHasher
    {
        public string Hash(string password) => BCrypt.Net.BCrypt.HashPassword(password);
        public bool Verify(string password, string hash) => BCrypt.Net.BCrypt.Verify(password, hash);
    }
}
