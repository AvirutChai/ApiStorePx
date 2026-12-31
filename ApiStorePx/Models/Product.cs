using System.ComponentModel.DataAnnotations;
using System.Net.ServerSentEvents;

namespace ApiStorePx.Models
{
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string? ImageUrl { get; set; }
        public decimal SellPrice { get; set; }
        public int Stock { get; set; }
        public decimal AvgCost { get; set; }
        public DateTime CreateAt { get; set; } = DateTime.Now;
        public DateTime? UpdateAt { get; set; }
        public int? CategoryId { get; set; }        
        public Category? Category { get; set; }     
        public ICollection<Restock> restocks { get; set; } = new List<Restock>();
        public ICollection<SaleItem> saleItems { get; set; } = new List<SaleItem>();
    }
}
