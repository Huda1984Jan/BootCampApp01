namespace BootCamp_App.Models
{
    public class Product
    {
        public int Id { get;set; }
        public string ProductName { get; set; }
        public decimal Price { get; set; } = 0;
        public int Qty { get; set; }
        // FK
        public int CategoryId { get; set; }
        public virtual Category? Category { get; set; }
    }
}
