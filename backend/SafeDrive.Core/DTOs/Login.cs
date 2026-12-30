namespace SafeDrive.Core.DTOs
{
    public record LoginDto(string Email, string Password);

    public record LoginResponseDto(string Token, UserResponseDto User, bool MustChangePassword);

    public record ChangePasswordDto(string CurrentPassword, string NewPassword, string ConfirmNewPassword);
}
