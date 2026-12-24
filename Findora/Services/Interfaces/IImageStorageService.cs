namespace Findora.Services.Interfaces
{
    public interface IImageStorageService
    {
        Task<string> UploadAsync(IFormFile file);
        void Delete(string path);
    }
}
