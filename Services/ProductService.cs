using FreshCart.API.Data;
using FreshCart.API.DTOs.Product;
using FreshCart.API.Models;
using Microsoft.EntityFrameworkCore;

namespace FreshCart.API.Services
{
    public class ProductService
    {
        private readonly AppDbContext _context;

        public ProductService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<ProductDto>> GetAllAsync(int page = 1, int limit = 10)
        {
            return await _context.Products
                .Include(p => p.Category)
                .Include(p => p.Brand)
                .Skip((page - 1) * limit)
                .Take(limit)
                .Select(p => new ProductDto
                {
                    Id = p.Id,
                    Title = p.Title,
                    Description = p.Description,
                    Price = p.Price,
                    PriceAfterDiscount = p.PriceAfterDiscount,
                    ImageCover = p.ImageCover,
                    Quantity = p.Quantity,
                    RatingsAverage = p.RatingsAverage,
                    RatingsQuantity = p.RatingsQuantity,
                    CategoryName = p.Category.Name,
                    BrandName = p.Brand.Name
                })
                .ToListAsync();
        }

        public async Task<ProductDto?> GetByIdAsync(int id)
        {
            return await _context.Products
                .Include(p => p.Category)
                .Include(p => p.Brand)
                .Where(p => p.Id == id)
                .Select(p => new ProductDto
                {
                    Id = p.Id,
                    Title = p.Title,
                    Description = p.Description,
                    Price = p.Price,
                    PriceAfterDiscount = p.PriceAfterDiscount,
                    ImageCover = p.ImageCover,
                    Quantity = p.Quantity,
                    RatingsAverage = p.RatingsAverage,
                    RatingsQuantity = p.RatingsQuantity,
                    CategoryName = p.Category.Name,
                    BrandName = p.Brand.Name
                })
                .FirstOrDefaultAsync();
        }

        public async Task<List<object>> GetCategoriesAsync()
        {
            return await _context.Categories
                .Select(c => (object)new
                {
                    _id = c.Id,
                    name = c.Name,
                    image = c.Image
                })
                .ToListAsync();
        }

        public async Task<List<object>> GetBrandsAsync()
        {
            return await _context.Brands
                .Select(b => (object)new
                {
                    _id = b.Id,
                    name = b.Name,
                    image = b.Image
                })
                .ToListAsync();
        }

        public async Task<object?> GetBrandByIdAsync(int id)
        {
            return await _context.Brands
                .Where(b => b.Id == id)
                .Select(b => (object)new
                {
                    _id = b.Id,
                    name = b.Name,
                    image = b.Image
                })
                .FirstOrDefaultAsync();
        }
    }
}