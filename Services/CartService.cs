using FreshCart.API.Data;
using FreshCart.API.Models;
using Microsoft.EntityFrameworkCore;

namespace FreshCart.API.Services
{
    public class CartService
    {
        private readonly AppDbContext _context;

        public CartService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<object> AddToCartAsync(int userId, int productId)
        {
            var cart = await _context.Carts
                .Include(c => c.CartItems)
                .FirstOrDefaultAsync(c => c.UserId == userId);

            if (cart == null)
            {
                cart = new Cart { UserId = userId };
                _context.Carts.Add(cart);
                await _context.SaveChangesAsync();
            }

            var product = await _context.Products.FindAsync(productId);
            if (product == null) return null!;

            var existingItem = cart.CartItems.FirstOrDefault(i => i.ProductId == productId);
            if (existingItem != null)
                existingItem.Count++;
            else
                cart.CartItems.Add(new CartItem { ProductId = productId, Count = 1, Price = product.Price });

            await _context.SaveChangesAsync();
            return new { status = "success", message = "Product added successfully" };
        }

        public async Task<object?> GetCartAsync(int userId)
        {
            var cart = await _context.Carts
                .Include(c => c.CartItems)
                .ThenInclude(i => i.Product)
                .FirstOrDefaultAsync(c => c.UserId == userId);

            if (cart == null) return null;

            var products = cart.CartItems.Select(i => new
            {
                count = i.Count,
                price = i.Price,
                product = new
                {
                    _id = i.Product.Id,
                    title = i.Product.Title,
                    imageCover = i.Product.ImageCover,
                    price = i.Product.Price
                }
            }).ToList();

            return new
            {
                status = "success",
                numOfCartItems = cart.CartItems.Count,
                data = new
                {
                    _id = cart.Id,
                    products,
                    totalCartPrice = cart.CartItems.Sum(i => i.Price * i.Count)
                }
            };
        }

        public async Task<object?> UpdateCartAsync(int userId, int productId, int count)
        {
            var cart = await _context.Carts
                .Include(c => c.CartItems)
                .ThenInclude(i => i.Product)
                .FirstOrDefaultAsync(c => c.UserId == userId);

            if (cart == null) return null;

            var item = cart.CartItems.FirstOrDefault(i => i.ProductId == productId);
            if (item == null) return null;

            item.Count = count;
            await _context.SaveChangesAsync();

            var products = cart.CartItems.Select(i => new
            {
                count = i.Count,
                price = i.Price,
                product = new
                {
                    _id = i.Product.Id,
                    title = i.Product.Title,
                    imageCover = i.Product.ImageCover,
                    price = i.Product.Price
                }
            }).ToList();

            return new
            {
                status = "success",
                numOfCartItems = cart.CartItems.Count,
                data = new
                {
                    _id = cart.Id,
                    products,
                    totalCartPrice = cart.CartItems.Sum(i => i.Price * i.Count)
                }
            };
        }

        public async Task<object?> RemoveFromCartAsync(int userId, int productId)
        {
            var cart = await _context.Carts
                .Include(c => c.CartItems)
                .ThenInclude(i => i.Product)
                .FirstOrDefaultAsync(c => c.UserId == userId);

            if (cart == null) return null;

            var item = cart.CartItems.FirstOrDefault(i => i.ProductId == productId);
            if (item != null)
            {
                cart.CartItems.Remove(item);
                await _context.SaveChangesAsync();
            }

            var products = cart.CartItems.Select(i => new
            {
                count = i.Count,
                price = i.Price,
                product = new
                {
                    _id = i.Product.Id,
                    title = i.Product.Title,
                    imageCover = i.Product.ImageCover,
                    price = i.Product.Price
                }
            }).ToList();

            return new
            {
                status = "success",
                numOfCartItems = cart.CartItems.Count,
                data = new
                {
                    _id = cart.Id,
                    products,
                    totalCartPrice = cart.CartItems.Sum(i => i.Price * i.Count)
                }
            };
        }

        public async Task<bool> ClearCartAsync(int userId)
        {
            var cart = await _context.Carts
                .Include(c => c.CartItems)
                .FirstOrDefaultAsync(c => c.UserId == userId);

            if (cart == null) return false;

            cart.CartItems.Clear();
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
