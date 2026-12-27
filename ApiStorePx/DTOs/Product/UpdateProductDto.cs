using System.ComponentModel.DataAnnotations;

namespace ApiStorePx.DTOs.Product
{
    public class UpdateProductDto
    {
        public string Name { get; set; } = string.Empty;

        [MaxLength(50)]
        public string? Category { get; set; }
        public decimal SellPrice { get; set; }
    }
}
