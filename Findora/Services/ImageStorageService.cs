using Findora.Services.Interfaces;

namespace Findora.Services
{
    public class ImageStorageService : IImageStorageService
    {
        private static readonly string[] AllowedExtensions = { ".jpg", ".jpeg", ".png", ".webp" };
        private const long MaxFileSize = 3 * 1024 * 1024;
        private readonly IWebHostEnvironment _env;

        public ImageStorageService(IWebHostEnvironment env) 
        {
            _env = env;
        }
        public async Task<string> UploadAsync(IFormFile file)
        {
            if (file == null || file.Length == 0)
                throw new ArgumentException("Please choose an image.");

            if (file.Length > MaxFileSize)
                throw new ArgumentException("Image must be 3MB or smaller.");

            var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (!AllowedExtensions.Contains(extension))
                throw new ArgumentException("Only JPG, PNG or WEBP images are allowed.");

            var folder = Path.Combine(_env.WebRootPath, "uploads", "places");
            Directory.CreateDirectory(folder);

            var fileName = $"{Guid.NewGuid()}{extension}";
            var fullPath = Path.Combine(folder, fileName);

            await using var stream = new FileStream(fullPath, FileMode.CreateNew);
            await file.CopyToAsync(stream);

            return $"/uploads/places/{fileName}";
        }
        public void Delete(string path)
        {
            if (string.IsNullOrWhiteSpace(path) || !path.StartsWith("/uploads/places/"))
                return;

            var fileName = Path.GetFileName(path);
            var fullPath = Path.Combine(_env.WebRootPath, "uploads", "places", fileName);

            if (File.Exists(fullPath))
                File.Delete(fullPath);
        }

    }
}
