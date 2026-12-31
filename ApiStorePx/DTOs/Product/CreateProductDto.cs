using System.ComponentModel.DataAnnotations;

namespace ApiStorePx.DTOs.Product
{
    public class CreateProductDto
    {
        public string Name { get; set; } = string.Empty;

        public int CategoryId { get; set; }
        public decimal SellPrice { get; set; }

        // ไม่บังคับ รองรับ JPG, PNG, WEBP ขนาดไม่เกิน 5 MB
        public IFormFile? Image { get; set; }
    }
}
