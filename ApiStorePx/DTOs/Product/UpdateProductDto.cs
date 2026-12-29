using System.ComponentModel.DataAnnotations;

namespace ApiStorePx.DTOs.Product
{
    public class UpdateProductDto
    {
        public string Name { get; set; } = string.Empty;

        public int CategoryId { get; set; }
        public decimal SellPrice { get; set; }
    }
}
