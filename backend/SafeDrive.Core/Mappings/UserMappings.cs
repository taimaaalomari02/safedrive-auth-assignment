using SafeDrive.Core.DTOs;
using SafeDrive.Core.Entities;
using SafeDrive.Core.Enums;

namespace SafeDrive.Core.Mappings
{
    public static class UserMappings
    {
        public static UserResponseDto ToDto(this User user)
        {
            return new UserResponseDto(user.FullName, user.Email, user.PhoneNumber, user.PhotoUrl, user.Role?.Name??string.Empty, user.JoinedAt, user.CurrentScore, user.RiskLevel, user.LicenceNumber);

        }

        public static UserListResponseDto ToDtoList(this User user)
        {
            return new UserListResponseDto(user.Id, user.FullName, user.Email, user.PhoneNumber, user.Role?.Name ?? string.Empty, user.IsActive, user.JoinedAt, user.CurrentScore, user.RiskLevel, user.LicenceNumber);
        }

        public static User ToEntity(this CreateUserDto dto)
        {
            return new User
            {
                FullName = dto.FullName,
                Email = dto.Email,
                PhoneNumber = dto.PhoneNumber,
                RoleId= dto.RoleId,
                LicenceNumber= dto.LicenceNumber,
            };
        }
    }
}
