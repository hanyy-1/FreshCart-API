namespace FreshCart.API.Models
{
    public class OrderItem
    {
        public int Id { get; set; }
        public int Count { get; set; }
        public double Price { get; set; }

        public int OrderId { get; set; }
        public Order Order { get; set; } = null!;

        public int ProductId { get; set; }
        public Product Product { get; set; } = null!;
    }
}
