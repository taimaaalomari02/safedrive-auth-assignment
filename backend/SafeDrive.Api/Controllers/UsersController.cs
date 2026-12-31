using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SafeDrive.Core.DTOs;
using SafeDrive.Core.DTOs.Common;
using SafeDrive.Core.Enums;
using SafeDrive.Core.Service;
using Microsoft.AspNetCore.RateLimiting;


namespace SafeDrive.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController(IUserService userService) : ControllerBase
    {

        [Route("createAccount")]
        [HttpPost]
        [Authorize]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<UserResponseDto>> CreateAccount([FromBody] CreateUserDto userDto)
        {
            var createdUser = await userService.CreateAccount(userDto);
            return Ok(createdUser);
        }


        [Route("ChangePassword")]
        [HttpPost]
        [Authorize(Policy = "AnyAuthenticated")]
        public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordDto dto)
        {
            var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!int.TryParse(userIdClaim, out var userId))
                return Unauthorized();

            var result = await userService.ChangePasswordAsync(userId, dto);
            return Ok(result);
        }

        [EnableRateLimiting("login-limit")]
        [HttpPost("login")]
        public async Task<ActionResult<LoginResponseDto>> Login([FromBody] LoginDto dto)
        {
            var result = await userService.LoginAsync(dto);
            return Ok(result);
        }


        [Route("updateYourProfile")]
        [HttpPut]
        [Authorize]
        public async Task<ActionResult<UserResponseDto>> UpdateProfile([FromBody] UpdateUserProfileDto dto)
        {
            var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!int.TryParse(userIdClaim, out var userId))
                return Unauthorized();
            var result = await userService.UpdateMyProfileAsync(userId, dto);
            return Ok(result);
        }


        [Route("myProfile")]
        [HttpGet]
        [Authorize]
        public async Task<ActionResult<UserResponseDto>> GetMyProfile()
        {
            var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (!int.TryParse(userIdClaim, out var userId))
                return Unauthorized();

            var result = await userService.GetMyProfileAsync(userId);

            return Ok(result);
        }


        [Route("uploadProfilePhoto")]
        [HttpPost]
        [Authorize]
        public async Task<ActionResult<UserResponseDto>> UploadProfilePhoto(IFormFile file)
        {
            var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (!int.TryParse(userIdClaim, out var userId))
                return Unauthorized();

            await using var stream = file.OpenReadStream();

            var result = await userService.UploadProfilePhotoAsync(userId,stream,file.FileName,file.Length);

            return Ok(result);
        }

        [Route("listsOfUsers")]
        [HttpGet]
        [Authorize]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<List<UserListResponseDto>>> ListsOfUsers(string? search)
        {
            var UsersList= await userService.GetAllUsers(search);
            return Ok(UsersList);
        }

        [Route("UserDeactivate/{id:int}")]
        [HttpPatch]
        [Authorize]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<UserListResponseDto>> Deactivate(int id)
        {
            var adminIdText = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (!int.TryParse(adminIdText, out var adminId))
                return Unauthorized();

            var result = await userService.DeactivateUserAsync(id, adminId);
            return Ok(result);
        }


        [Route("UserChangeRole/{id:int}/{roleId:int}")]
        [HttpPatch]
        [Authorize]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<UserListResponseDto>> ChangeRole(int id, int roleId)
        {
            var adminIdText = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (!int.TryParse(adminIdText, out var adminId))
                return Unauthorized();

            var result = await userService.ChangeUserRoleAsync(id, roleId, adminId);

            return Ok(result);
        }

        [Route("GetDrivers")]
        [HttpGet]
        [Authorize(Roles = "Admin,SafetyManager")]
        public async Task<ActionResult<PagedResponseDto<UserListResponseDto>>> GetDrivers([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10,[FromQuery] string? search = null,[FromQuery] RiskLevel? riskLevel = null, [FromQuery] string? sortBy = null, [FromQuery] bool sortDescending = false)
        {
            var result = await userService.GetDriversAsync(pageNumber, pageSize, search, riskLevel, sortBy, sortDescending);
            return Ok(result);
        }
        [HttpPost("register")]
        [AllowAnonymous]
        public async Task<ActionResult<UserResponseDto>> Register([FromBody] RegisterDto dto)
        {
            var createdUser = await userService.RegisterAsync(dto);
            return Ok(createdUser);
        }

        [HttpPost("forgot-password")]
        [AllowAnonymous]
        public async Task<IActionResult> ForgotPassword([FromBody] ForgotPasswordDto dto)
        {
            await userService.ForgotPasswordAsync(dto);
            return Ok(new { message = "If that email is registered, a password reset link has been sent." });
        }

        [HttpPost("reset-password")]
        [AllowAnonymous]
        public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordDto dto)
        {
            await userService.ResetPasswordAsync(dto);
            return Ok(new { message = "Password has been reset successfully. You can now log in." });
        }


    }
}
