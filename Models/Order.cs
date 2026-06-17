namespace FreshCart.API.Models
{
    public class Order
    {
        public int Id { get; set; }
        public string PaymentMethodType { get; set; } = "cash";
        public bool IsPaid { get; set; } = false;
        public DateTime? PaidAt { get; set; }
        public bool IsDelivered { get; set; } = false;
        public DateTime? DeliveredAt { get; set; }
        public double TotalOrderPrice { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public int UserId { get; set; }
        public User User { get; set; } = null!;

        public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
    }
}
