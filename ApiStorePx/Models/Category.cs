namespace ApiStorePx.Models
{
    public class Category
    {
        public int Id { get; set; }
        public string name { get; set; }
        public DateTime Create { get; set; } = DateTime.Now;
    }
}
