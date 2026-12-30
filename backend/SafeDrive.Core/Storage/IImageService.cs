using System;
using System.Collections.Generic;
using System.Text;

namespace SafeDrive.Core.Storage
{
    public interface IImageService
    {
        Task<string> SaveProfilePhotoAsync(Stream content, string fileName, long length);
        void DeleteProfilePhoto(string? photoUrl);

        Task<string> SaveVehicleImageAsync(Stream fileStream, string fileName, long fileLength);
        void DeleteImage(string? imageUrl);
    }
}