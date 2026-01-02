namespace LocalBazar.Utilities
{
    public interface IImageUploader
    {
        Task<string> UploadProductImageAsync(IFormFile file);
    }
}