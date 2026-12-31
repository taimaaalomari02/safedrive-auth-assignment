using SafeDrive.Core.DTOs;
using SafeDrive.Core.DTOs.Common;
using SafeDrive.Core.Entities;
using SafeDrive.Core.Enums;

namespace SafeDrive.Core.Service
{
    public interface IUserService
    {
        Task<UserResponseDto> CreateAccount(CreateUserDto userDto);
        Task<LoginResponseDto> LoginAsync(LoginDto dto);
        Task<LoginResponseDto> ChangePasswordAsync(int userId, ChangePasswordDto dto);
        Task<UserResponseDto> GetMyProfileAsync(int userId);
        Task<UserResponseDto> UpdateMyProfileAsync(int userId, UpdateUserProfileDto dto);
        Task<UserResponseDto> UploadProfilePhotoAsync(int userId,Stream content,string fileName,long length);
        Task<List<UserListResponseDto>> GetAllUsers(string? search);
        Task<UserListResponseDto> DeactivateUserAsync(int userId, int currentAdminId);
        Task<UserListResponseDto> ChangeUserRoleAsync(int userId, int newRoleId, int currentAdminId);
        Task<PagedResponseDto<UserListResponseDto>> GetDriversAsync(int pageNumber, int pageSize, string? search,RiskLevel? riskLevel, string? sortBy, bool sortDescending);
        Task<UserResponseDto> RegisterAsync(RegisterDto dto);
        Task ForgotPasswordAsync(ForgotPasswordDto dto);
        Task ResetPasswordAsync(ResetPasswordDto dto);


    }
}