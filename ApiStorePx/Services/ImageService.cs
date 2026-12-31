using ApiStorePx.Services.IServices;

namespace ApiStorePx.Services
{
    public class ImageService : IImageService
    {
        private const long MaxSize = 5 * 1024 * 1024;
        private readonly string _folder;
        private readonly ILogger<ImageService> _logger;

        public ImageService(IWebHostEnvironment environment, ILogger<ImageService> logger)
        {
            _folder = Path.Combine(environment.ContentRootPath, "Uploads", "products");
            _logger = logger;
        }

        public async Task<string> SaveProductImageAsync(IFormFile image)
        {
            if (image.Length > MaxSize)
                throw new ArgumentException("รูปภาพต้องมีขนาดไม่เกิน 5 MB");

            await using var input = image.OpenReadStream();
            var header = new byte[12];
            var length = await input.ReadAtLeastAsync(header, header.Length, throwOnEndOfStream: false);
            var extension = GetExtension(header.AsSpan(0, length))
                ?? throw new ArgumentException("รองรับเฉพาะรูป JPG, PNG และ WEBP");
            input.Position = 0;

            // ตั้งชื่อใหม่เสมอ กันชื่อซ้ำและไม่เชื่อชื่อไฟล์ที่ส่งมา
            var fileName = $"{Guid.NewGuid():N}{extension}";
            Directory.CreateDirectory(_folder);
            await using var output = File.Create(Path.Combine(_folder, fileName));
            await input.CopyToAsync(output);

            return $"/uploads/products/{fileName}";
        }

        public void Delete(string? imageUrl)
        {
            if (string.IsNullOrEmpty(imageUrl)) return;

            try
            {
                File.Delete(Path.Combine(_folder, Path.GetFileName(imageUrl)));
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                _logger.LogWarning(ex, "ลบรูปสินค้าไม่สำเร็จ: {ImageUrl}", imageUrl);
            }
        }

        // ดูชนิดรูปจากข้อมูลจริงในไฟล์ ไม่ใช่จากนามสกุล
        private static string? GetExtension(ReadOnlySpan<byte> header)
        {
            if (header.StartsWith(new byte[] { 0xFF, 0xD8, 0xFF })) return ".jpg";
            if (header.StartsWith(new byte[] { 0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A })) return ".png";
            if (header.Length >= 12 && header.StartsWith("RIFF"u8) && header[8..].StartsWith("WEBP"u8)) return ".webp";
            return null;
        }
    }
}
