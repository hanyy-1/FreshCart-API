using FreshCart.API.Data;
using FreshCart.API.Models;
using Microsoft.EntityFrameworkCore;

namespace FreshCart.API.Services
{
    public class WishlistService
    {
        private readonly AppDbContext _context;

        public WishlistService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<object> AddToWishlistAsync(int userId, int productId)
        {
            var existing = await _context.WishlistItems
                .FirstOrDefaultAsync(w => w.UserId == userId && w.ProductId == productId);

            if (existing == null)
            {
                _context.WishlistItems.Add(new WishlistItem
                {
                    UserId = userId,
                    ProductId = productId
                });
                await _context.SaveChangesAsync();
            }

            return await GetWishlistAsync(userId);
        }

        public async Task<object> GetWishlistAsync(int userId)
        {
            var items = await _context.WishlistItems
                .Include(w => w.Product)
                .Where(w => w.UserId == userId)
                .Select(w => new
                {
                    _id = w.Product.Id,
                    title = w.Product.Title,
                    price = w.Product.Price,
                    imageCover = w.Product.ImageCover,
                    ratingsAverage = w.Product.RatingsAverage
                })
                .ToListAsync();

            return new
            {
                status = "success",
                count = items.Count,
                data = items
            };
        }

        public async Task<object> RemoveFromWishlistAsync(int userId, int productId)
        {
            var item = await _context.WishlistItems
                .FirstOrDefaultAsync(w => w.UserId == userId && w.ProductId == productId);

            if (item != null)
            {
                _context.WishlistItems.Remove(item);
                await _context.SaveChangesAsync();
            }

            return await GetWishlistAsync(userId);
        }
    }
}
