namespace ApiStorePx.Models
{
    public class Category
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public DateTime Create { get; set; } = DateTime.Now;
        public DateTime? UpdateAt { get; set; }
    }
}
