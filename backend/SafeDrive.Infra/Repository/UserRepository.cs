using Microsoft.EntityFrameworkCore;
using SafeDrive.Core.Entities;
using SafeDrive.Core.Enums;
using SafeDrive.Core.Repository;
using SafeDrive.Infra.Data;

namespace SafeDrive.Infra.Repository
{
    public class UserRepository(AppDbContext db) : IUserRepository
    {
        public async Task<User> CreateAccount(User user)
        {
            await db.Users.AddAsync(user);
            await db.SaveChangesAsync();

            return await db.Users
                .Include(u => u.Role)
                .FirstAsync(u => u.Id == user.Id);
        }

        public async Task<User?> GetByEmail(string email)
        {
            return await db.Users
                .AsNoTracking()
                .Include(u => u.Role)
                .FirstOrDefaultAsync(u => u.Email == email);
        }

        public async Task<bool> RoleExistsAsync(int roleId)
        {
            return await db.Roles.AnyAsync(r => r.Id == roleId);
        }

        //Update Password first time
        public async Task<User?> GetByIdAsync(int id)
        {
            return await db.Users
                .Include(u => u.Role)
                .FirstOrDefaultAsync(u => u.Id == id);
        }

        public async Task UpdateAsync(User user)
        {
            await db.SaveChangesAsync();

        }


        public async Task<List<User>> GetAllUsers(string? search)
        {
            //GetAll
            if (string.IsNullOrWhiteSpace(search))
            {
                return await db.Users
                    .AsNoTracking()
                    .Include(u => u.Role)
                    .OrderBy(u => u.Id)
                    .ToListAsync();
            }

            //GetByName
            return await db.Users
                .AsNoTracking()
                .Include(u => u.Role)
                .Where(u => u.FullName.ToLower().Contains(search.ToLower()))
                .OrderBy(u => u.Id)
                .ToListAsync();
        }

        public async Task<string?> GetRoleNameAsync(int roleId)
        {
            return await db.Roles
                .Where(r => r.Id == roleId)
                .Select(r => r.Name)
                .FirstOrDefaultAsync();
        }

        public async Task<(IReadOnlyList<User> Items, int TotalCount)> GetDriversPagedAsync( int pageNumber, int pageSize, string? search, RiskLevel? riskLevel, string? sortBy, bool sortDescending)
        {
            var query = db.Users
                .AsNoTracking()
                .Include(u => u.Role)
                .Where(u => u.Role!.Name == "Driver").AsQueryable();

            if (riskLevel.HasValue)
                query = query.Where(u => u.RiskLevel == riskLevel.Value);

            if (!string.IsNullOrWhiteSpace(search))
            {
                var term = search.Trim().ToLower();
                query = query.Where(u =>
                    u.FullName.ToLower().Contains(term) ||
                    u.Email.ToLower().Contains(term) ||
                    (u.LicenceNumber != null && u.LicenceNumber.ToLower().Contains(term)));
            }

            var totalCount = await query.CountAsync();

            query = sortBy?.Trim().ToLower() switch
            {
                "score" => sortDescending
                    ? query.OrderBy(u => u.CurrentScore == null)
                           .ThenByDescending(u => u.CurrentScore)
                           .ThenBy(u => u.Id)
                    : query.OrderBy(u => u.CurrentScore == null)
                           .ThenBy(u => u.CurrentScore)
                           .ThenBy(u => u.Id),
                _ => sortDescending
                    ? query.OrderByDescending(u => u.FullName).ThenBy(u => u.Id)
                    : query.OrderBy(u => u.FullName).ThenBy(u => u.Id)
            };

            var items = await query
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return (items, totalCount);
        }

        public async Task<User?> GetByResetTokenAsync(string token)
        {
            return await db.Users
                .Include(u => u.Role)
                .FirstOrDefaultAsync(u => u.PasswordResetToken == token);
        }

        public async Task<int?> GetRoleIdByNameAsync(string roleName)
        {
            return await db.Roles
                .Where(r => r.Name == roleName)
                .Select(r => (int?)r.Id)
                .FirstOrDefaultAsync();
        }


    }

}

