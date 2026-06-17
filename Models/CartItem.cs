namespace FreshCart.API.Models
{
    public class CartItem
    {
        public int Id { get; set; }
        public int Count { get; set; }
        public double Price { get; set; }

        public int CartId { get; set; }
        public Cart Cart { get; set; } = null!;

        public int ProductId { get; set; }
        public Product Product { get; set; } = null!;
    }
}
