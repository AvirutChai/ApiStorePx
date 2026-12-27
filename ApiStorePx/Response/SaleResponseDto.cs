using ApiStorePx.Models;

namespace ApiStorePx.Response
{
    public class SaleResponseDto
    {
        public string Id { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public PaymentMethod PaymentMethod { get; set; }
        public decimal Total { get; set; }
        public decimal Cost { get; set; }
        public decimal Profit { get; set; }
        public List<SaleItemResponseDto> Items { get; set; } = new();
    }

    public class SaleItemResponseDto
    {
        public int ProductId { get; set; }
        public string Name { get; set; } = string.Empty;
        public int Qty { get; set; }
        public decimal SellPrice { get; set; }
        public decimal UnitCost { get; set; }
    }
}
