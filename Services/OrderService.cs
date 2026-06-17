using FreshCart.API.Data;
using FreshCart.API.Models;
using Microsoft.EntityFrameworkCore;

namespace FreshCart.API.Services
{
    public class OrderService
    {
        private readonly AppDbContext _context;

        public OrderService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<object?> CreateCashOrderAsync(int userId, int cartId)
        {
            var cart = await _context.Carts
                .Include(c => c.CartItems)
                .ThenInclude(i => i.Product)
                .FirstOrDefaultAsync(c => c.Id == cartId && c.UserId == userId);

            if (cart == null || !cart.CartItems.Any()) return null;

            var order = new Order
            {
                UserId = userId,
                PaymentMethodType = "cash",
                TotalOrderPrice = cart.CartItems.Sum(i => i.Price * i.Count),
                OrderItems = cart.CartItems.Select(i => new OrderItem
                {
                    ProductId = i.ProductId,
                    Count = i.Count,
                    Price = i.Price
                }).ToList()
            };

            _context.Orders.Add(order);
            cart.CartItems.Clear();
            await _context.SaveChangesAsync();

            return new
            {
                status = "success",
                data = new
                {
                    _id = order.Id,
                    paymentMethodType = order.PaymentMethodType,
                    totalOrderPrice = order.TotalOrderPrice,
                    isPaid = order.IsPaid,
                    isDelivered = order.IsDelivered,
                    createdAt = order.CreatedAt
                }
            };
        }

        public async Task<object> GetUserOrdersAsync(int userId)
        {
            var orders = await _context.Orders
                .Include(o => o.OrderItems)
                .ThenInclude(i => i.Product)
                .Where(o => o.UserId == userId)
                .ToListAsync();

            var result = orders.Select(o => new
            {
                _id = o.Id,
                paymentMethodType = o.PaymentMethodType,
                totalOrderPrice = o.TotalOrderPrice,
                isPaid = o.IsPaid,
                isDelivered = o.IsDelivered,
                createdAt = o.CreatedAt,
                cartItems = o.OrderItems.Select(i => new
                {
                    product = new
                    {
                        _id = i.Product.Id,
                        title = i.Product.Title,
                        imageCover = i.Product.ImageCover,
                        price = i.Product.Price
                    },
                    count = i.Count,
                    price = i.Price
                }).ToList()
            }).ToList();

            return new { status = "success", results = orders.Count, data = result };
        }
    }
}
