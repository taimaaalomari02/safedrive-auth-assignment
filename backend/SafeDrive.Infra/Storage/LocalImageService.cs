using FluentValidation;
using FluentValidation.Results;
using SafeDrive.Core.Exceptions;
using SafeDrive.Core.Storage;

namespace SafeDrive.Infra.Storage
{
    public class LocalImageService : IImageService
    {
        private static readonly string[] AllowedExtensions = [".jpg", ".jpeg", ".png", ".webp"];

        private readonly string _profilesFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images", "profiles");
        private readonly string _vehiclesFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads", "vehicles");

        // Profile photos (FR-05)
        public async Task<string> SaveProfilePhotoAsync(Stream content, string fileName, long length)
        {
            // 1.Validate image size
            if (length == 0 || length > 2 * 1024 * 1024)
                throw new InvalidFileException("Image must be less than 2 MB.");

            // 2.Validate file ext
            var ext = Path.GetExtension(fileName).ToLower();

            if (!AllowedExtensions.Contains(ext))
                throw new InvalidFileException("Only jpg, jpeg, png and webp are allowed.");

            // 3.Create dir if not exist
            Directory.CreateDirectory(_profilesFolder);

            // 4.Generate a unique file name
            var name = $"{Guid.NewGuid()}{ext}";

            // 5.save img
            await using var file = File.Create(Path.Combine(_profilesFolder, name));
            await content.CopyToAsync(file);

            // 6.Return relative URL
            return "/images/profiles/" + name;
        }

        public void DeleteProfilePhoto(string? photoUrl)
        {
            if (string.IsNullOrEmpty(photoUrl))
                return;

            var path = Path.Combine(_profilesFolder, Path.GetFileName(photoUrl));

            if (File.Exists(path))
                File.Delete(path);
        }

        //Vehicle images (team) 
        public async Task<string> SaveVehicleImageAsync(Stream content, string fileName, long length)
        {
            if (length == 0 || length > 5 * 1024 * 1024)
                throw new ValidationException([new ValidationFailure("Photo", "Image must be between 1 byte and 5 MB.")]);

            var ext = Path.GetExtension(fileName).ToLowerInvariant();
            if (!AllowedExtensions.Contains(ext))
                throw new ValidationException([new ValidationFailure("Photo", "Only .jpg, .jpeg, .png, and .webp files are allowed.")]);

            Directory.CreateDirectory(_vehiclesFolder);
            var name = $"{Guid.NewGuid()}{ext}";

            await using var file = File.Create(Path.Combine(_vehiclesFolder, name));
            await content.CopyToAsync(file);

            return $"/uploads/vehicles/{name}";
        }

        public void DeleteImage(string? imageUrl)
        {
            if (string.IsNullOrWhiteSpace(imageUrl)) return;

            var path = Path.Combine(_vehiclesFolder, Path.GetFileName(imageUrl));

            if (File.Exists(path))
                File.Delete(path);
        }
    }
}