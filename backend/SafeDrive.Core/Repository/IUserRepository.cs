using SafeDrive.Core.Entities;
using SafeDrive.Core.Enums;

namespace SafeDrive.Core.Repository
{
    public interface IUserRepository
    {
        Task<User> CreateAccount(User user);

        //User? == null this => when email notFound 
        Task<User?> GetByEmail(string email);
        Task<bool> RoleExistsAsync(int roleId);

        //Update password after first login
        Task<User?> GetByIdAsync(int id);
        Task UpdateAsync(User user);
        Task<List<User>> GetAllUsers(string? search);
        Task<string?> GetRoleNameAsync(int roleId);
        Task<(IReadOnlyList<User> Items, int TotalCount)> GetDriversPagedAsync( int pageNumber, int pageSize, string? search, RiskLevel? riskLevel,string? sortBy, bool sortDescending);
        Task<User?> GetByResetTokenAsync(string token);
        Task<int?> GetRoleIdByNameAsync(string roleName);


    }
}
