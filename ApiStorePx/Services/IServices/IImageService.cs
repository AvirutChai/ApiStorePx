namespace ApiStorePx.Services.IServices
{
    public interface IImageService
    {
        /// <summary>บันทึกรูปแล้วคืนที่อยู่รูป เช่น /uploads/products/xxx.jpg</summary>
        Task<string> SaveProductImageAsync(IFormFile image);
        void Delete(string? imageUrl);
    }
}
