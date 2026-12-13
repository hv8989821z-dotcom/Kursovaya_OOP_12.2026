namespace BeltWarehouse.Models
{
    public class Product : BaseEntity
    {
        public int CategoryId { get; set; }
        public Category? Category { get; set; }

        public string? Article { get; set; }
        public string? Name { get; set; }
        public string? Material { get; set; }
        public string? Color { get; set; }
        public int Size { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }

        public void UpdateQuantity(int amount)
        {
            Quantity += amount;
        }
    }
}