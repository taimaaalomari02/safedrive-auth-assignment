using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using SafeDrive.Core.DTOs;
using SafeDrive.Core.DTOs.Common;
using SafeDrive.Core.Entities;
using SafeDrive.Core.Enums;
using SafeDrive.Core.Exceptions;
using SafeDrive.Core.Mappings;
using SafeDrive.Core.Repository;
using SafeDrive.Core.Security;
using SafeDrive.Core.Service;
using SafeDrive.Core.Storage;

namespace SafeDrive.Infra.Service
{
    public class UserService(IUserRepository userRepository, IPasswordHasher passwordHasher, ITokenService tokenService, IValidator<CreateUserDto> validator, IValidator<ChangePasswordDto> changePasswordValidator, IValidator<LoginDto> loginValidator, IImageService imageService, IValidator<UpdateUserProfileDto> updateProfileValidator) :IUserService
    {
        public async Task<UserResponseDto> CreateAccount(CreateUserDto userDto)
        {
            // validate using validators file to validate DTO =>CreateUserDto
            await validator.ValidateAndThrowAsync(userDto);

            // email is uique??
            var StandardizingEmailFormat = userDto.Email.Trim().ToLower();
            var existingUser = await userRepository.GetByEmail(StandardizingEmailFormat);
            if (existingUser is not null)
                throw new AppExceptions.ConflictException("Email is already registered");

            // check if role exists in DB before saving
            var roleExists = await userRepository.RoleExistsAsync(userDto.RoleId);
            if (!roleExists)
                throw new KeyNotFoundException($"Role with Id {userDto.RoleId} does not exist");

            // DTOuser to Entity to save new User in DB
            var user = userDto.ToEntity();

            user.Email = StandardizingEmailFormat;
            user.PasswordHash = passwordHasher.Hash(userDto.Password);
            user.IsActive = true;
            user.MustChangePassword = true;
            user.JoinedAt = DateTime.UtcNow;

            try
            {
                //save new user data in DB ===== User Done====== then go to repo to create really
                var createdUser = await userRepository.CreateAccount(user);

                // return userRes..Dto to user UI
                return createdUser.ToDto();
            }
            catch (DbUpdateException ex) when (ex.InnerException is PostgresException { SqlState: PostgresErrorCodes.UniqueViolation })
            {
                // two requests passed the GetByEmail check at the same time; the DB unique index caught the second one
                throw new AppExceptions.ConflictException("Email is already registered");
            }
           
        }


        public async Task<LoginResponseDto> LoginAsync(LoginDto dto)
        {
            await loginValidator.ValidateAndThrowAsync(dto);
            var StandardizingEmailFormat = dto.Email.Trim().ToLower();
            var user = await userRepository.GetByEmail(StandardizingEmailFormat);

            if (user is null || !user.IsActive || !passwordHasher.Verify(dto.Password, user.PasswordHash))
            {
                throw new UnauthorizedAccessException("Invalid email or password");
            }

            var (token, _) = tokenService.CreateToken(user);

            return new LoginResponseDto(token, user.ToDto(), user.MustChangePassword);
        }


        public async Task<LoginResponseDto> ChangePasswordAsync(int userId, ChangePasswordDto dto)
        {
            await changePasswordValidator.ValidateAndThrowAsync(dto);

            var user = await userRepository.GetByIdAsync(userId)
                ?? throw new KeyNotFoundException("User not found");

            if (!passwordHasher.Verify(dto.CurrentPassword, user.PasswordHash))
                throw new AppExceptions.BadRequestException("Current password is incorrect");

            user.PasswordHash = passwordHasher.Hash(dto.NewPassword);
            user.MustChangePassword = false;

            await userRepository.UpdateAsync(user);

            var (token, _) = tokenService.CreateToken(user);

            return new LoginResponseDto(
                token,
                user.ToDto(),
                user.MustChangePassword
            );
        }



        public async Task<UserResponseDto> GetMyProfileAsync(int userId)
        {
            var user = await userRepository.GetByIdAsync(userId)
                ?? throw new KeyNotFoundException("User not found");

            return user.ToDto();
        }


        public async Task<UserResponseDto> UpdateMyProfileAsync(int userId, UpdateUserProfileDto dto)
        {
            await updateProfileValidator.ValidateAndThrowAsync(dto);

            var user = await userRepository.GetByIdAsync(userId)
                ?? throw new KeyNotFoundException("User not found");

            user.FullName = dto.FullName.Trim();
            user.PhoneNumber = dto.PhoneNumber.Trim();

            await userRepository.UpdateAsync(user);

            return user.ToDto();
        }


        public async Task<UserResponseDto> UploadProfilePhotoAsync(int userId, Stream content,string fileName,long length)
        {
            //Get current user
            var user = await userRepository.GetByIdAsync(userId)
                ?? throw new KeyNotFoundException("User not found");

            var oldPhotoUrl = user.PhotoUrl;

            //Save image and get its URL
            var photoUrl = await imageService.SaveProfilePhotoAsync(content,fileName,length);

            //Update user's photo URL
            user.PhotoUrl = photoUrl;

            //Save changes in database
            await userRepository.UpdateAsync(user);

            imageService.DeleteProfilePhoto(oldPhotoUrl);
            //Return updated user data
            return user.ToDto();
        }

        public async Task<List<UserListResponseDto>> GetAllUsers(string? search)
        {
            var users = await userRepository.GetAllUsers(search);
            var data =users.Select(x => x.ToDtoList()).ToList();

            return data;
        }


        public async Task<UserListResponseDto> DeactivateUserAsync(int userId, int currentAdminId)
        {
            var user = await userRepository.GetByIdAsync(userId)
                ?? throw new KeyNotFoundException("User not found");

            if (userId == currentAdminId)
                throw new AppExceptions.BadRequestException("Ooops ... You can't deactivate your account");

            if (!user.IsActive)
                throw new AppExceptions.BadRequestException("User is already deactivated");

            user.IsActive = false;

            await userRepository.UpdateAsync(user);

            return user.ToDtoList();
        }



        public async Task<UserListResponseDto> ChangeUserRoleAsync(int userId, int newRoleId, int currentAdminId)
        {
            var user = await userRepository.GetByIdAsync(userId)
                ?? throw new KeyNotFoundException("User not found");

            if (userId == currentAdminId)
                throw new AppExceptions.BadRequestException("You can't change your own role");

            var roleName = await userRepository.GetRoleNameAsync(newRoleId)
                ?? throw new KeyNotFoundException("Role not found");

            if (user.RoleId == newRoleId)
                throw new AppExceptions.BadRequestException("User already has this role");

            user.RoleId = newRoleId;
            await userRepository.UpdateAsync(user);

            user.Role = new Role
            {
                Id = newRoleId,
                Name = roleName
            };

            return user.ToDtoList();
        }

        public async Task<PagedResponseDto<UserListResponseDto>> GetDriversAsync(int pageNumber,int pageSize, string? search, RiskLevel? riskLevel, string? sortBy, bool sortDescending)
        {
            var safePageNumber = Math.Max(1, pageNumber);
            var safePageSize = Math.Clamp(pageSize, 1, 100);

            var (items, totalCount) = await userRepository.GetDriversPagedAsync(safePageNumber, safePageSize, search, riskLevel, sortBy, sortDescending);

            var todtos = items.Select(u => u.ToDtoList()).ToList();
            var totalPages = (int)Math.Ceiling(totalCount / (double)safePageSize);

            return new PagedResponseDto<UserListResponseDto>(todtos, safePageNumber, safePageSize, totalCount, totalPages);
        }


    }
}
