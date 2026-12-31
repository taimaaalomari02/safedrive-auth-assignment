using SafeDrive.Core.Enums;

namespace SafeDrive.Core.DTOs
{
    //Create from Admin Site ...create account for different users(Driver,Safety Manager)
    public record CreateUserDto(string FullName, string Email, string PhoneNumber, string Password, int RoleId, string? LicenceNumber);
    public record AdminUpdateUserDto(string FullName, string Email, string PhoneNumber, int RoleId, string? LicenceNumber, bool IsActive);
    public record UpdateUserProfileDto(string FullName, string PhoneNumber);
    public record UserResponseDto(string FullName, string Email, string PhoneNumber, string? PhotoUrl, string RoleName, DateTime? JoinedAt, decimal? CurrentScore, RiskLevel RiskLevel, string? LicenceNumber);
    public record UserListResponseDto(int Id, string FullName, string Email, string PhoneNumber, string RoleName, bool IsActive, DateTime? JoinedAt, decimal? CurrentScore, RiskLevel RiskLevel, string? LicenceNumber);
    public record RegisterDto(
    string FullName,
    string Email,
    string Password,
    string ConfirmPassword,
    string? PhoneNumber = null,
    string? LicenceNumber = null);

    public record ForgotPasswordDto(string Email);

    public record ResetPasswordDto(
        string Token,
        string NewPassword,
        string ConfirmPassword);


}
