namespace LocalBazar.Utilities
{
    public class ImageUploader : IImageUploader
    {
        private readonly IWebHostEnvironment _env;
        public ImageUploader(IWebHostEnvironment env)
        {
            _env = env;
        }

        public async Task<string> UploadProductImageAsync(IFormFile file)
        {
            if (file == null || file.Length == 0) return null;
            var uploads = Path.Combine(_env.WebRootPath, "images", "products");
            if (!Directory.Exists(uploads)) Directory.CreateDirectory(uploads);
            var fileName = $"{Guid.NewGuid()}{Path.GetExtension(file.FileName)}";
            var filePath = Path.Combine(uploads, fileName);
            using var stream = new FileStream(filePath, FileMode.Create);
            await file.CopyToAsync(stream);
            return $"/Images/products/{fileName}";
        }
    }
}