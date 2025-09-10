namespace BootCamp_App.Models
{
    public class Product
    {
        public int Id { get;set; }
        public string ProductName { get; set; }
        public decimal Price { get; set; } = 0;
        public int CatId { get; set; }
        public virtual Category? Category { get; set; }
    }
}
