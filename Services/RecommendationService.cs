using FreshCart.API.Data;
using Microsoft.EntityFrameworkCore;
using System.Text;
using System.Text.Json;

namespace FreshCart.API.Services
{
    public class RecommendationService
    {
        private readonly AppDbContext _context;
        private readonly IConfiguration _config;
        private readonly HttpClient _httpClient;

        public RecommendationService(AppDbContext context, IConfiguration config, HttpClient httpClient)
        {
            _context = context;
            _config = config;
            _httpClient = httpClient;
        }

        public async Task<object> GetRecommendationsAsync(int userId, int currentProductId)
        {
            // 1. جيب المنتج الحالي
            var currentProduct = await _context.Products
                .Include(p => p.Category)
                .Include(p => p.Brand)
                .FirstOrDefaultAsync(p => p.Id == currentProductId);

            if (currentProduct == null)
                return new { status = "error", message = "Product not found" };

            // 2. جيب منتجات السلة
            var cart = await _context.Carts
                .Include(c => c.CartItems)
                .ThenInclude(i => i.Product)
                .ThenInclude(p => p.Category)
                .FirstOrDefaultAsync(c => c.UserId == userId);

            var cartProductNames = cart?.CartItems
                .Select(i => i.Product.Title)
                .ToList() ?? new List<string>();

            // 3. جيب منتجات نفس الـ Category فقط (غير المنتج الحالي)
            var allProducts = await _context.Products
                .Include(p => p.Category)
                .Include(p => p.Brand)
                .Where(p => p.Id != currentProductId && p.CategoryId == currentProduct.CategoryId)
                .Select(p => new
                {
                    p.Id,
                    p.Title,
                    p.Price,
                    p.RatingsAverage,
                    p.ImageCover,
                    Category = p.Category.Name,
                    Brand = p.Brand.Name
                })
                .ToListAsync();

            // لو مفيش منتجات كفاية ارجع Fallback مباشرة
            if (allProducts.Count == 0)
                return await GetFallbackRecommendations(currentProductId, currentProduct.CategoryId);

            // 4. جهز الـ prompt لـ Groq
            var jsonExample = "{\"recommendations\": [1, 2, 3, 4]}";
            var cartItems = cartProductNames.Any() ? string.Join(", ", cartProductNames) : "السلة فاضية";
            var productsJson = JsonSerializer.Serialize(allProducts);

            var prompt = "أنت نظام توصية منتجات لمتجر إلكتروني اسمه FreshCart.\n\n" +
                         "المستخدم يشوف المنتج ده دلوقتي:\n" +
                         $"- الاسم: {currentProduct.Title}\n" +
                         $"- الفئة: {currentProduct.Category.Name}\n" +
                         $"- البراند: {currentProduct.Brand.Name}\n" +
                         $"- السعر: {currentProduct.Price} جنيه\n\n" +
                         $"منتجات في سلته:\n{cartItems}\n\n" +
                         $"المنتجات المتاحة:\n{productsJson}\n\n" +
                         "اختار أحسن 4 منتجات تناسب المستخدم.\n\n" +
                         $"ارجع JSON فقط بالشكل ده:\n{jsonExample}";

            // 5. استدعي Groq API
            var groqApiKey = _config["GroqApiKey"];
            _httpClient.DefaultRequestHeaders.Clear();
            _httpClient.DefaultRequestHeaders.Add("Authorization", $"Bearer {groqApiKey}");

            var requestBody = new
            {
                model = "llama3-8b-8192",
                messages = new[]
                {
                    new { role = "user", content = prompt }
                },
                temperature = 0.3,
                max_tokens = 100
            };

            var response = await _httpClient.PostAsync(
                "https://api.groq.com/openai/v1/chat/completions",
                new StringContent(JsonSerializer.Serialize(requestBody), Encoding.UTF8, "application/json")
            );

            if (!response.IsSuccessStatusCode)
                return await GetFallbackRecommendations(currentProductId, currentProduct.CategoryId);

            // 6. استخرج الـ IDs من رد الـ AI
            var responseContent = await response.Content.ReadAsStringAsync();
            var groqResponse = JsonSerializer.Deserialize<JsonElement>(responseContent);
            var aiText = groqResponse
                .GetProperty("choices")[0]
                .GetProperty("message")
                .GetProperty("content")
                .GetString() ?? "";

            // 7. Parse الـ JSON من رد الـ AI
            List<int> recommendedIds;
            try
            {
                aiText = aiText.Trim();
                var start = aiText.IndexOf('{');
                var end = aiText.LastIndexOf('}');
                if (start >= 0 && end > start)
                    aiText = aiText[start..(end + 1)];

                var parsed = JsonSerializer.Deserialize<JsonElement>(aiText);
                recommendedIds = parsed.GetProperty("recommendations")
                    .EnumerateArray()
                    .Select(x => x.GetInt32())
                    .ToList();
            }
            catch
            {
                return await GetFallbackRecommendations(currentProductId, currentProduct.CategoryId);
            }

            // 8. جيب بيانات المنتجات المُوصى بيها
            var recommendedProducts = await _context.Products
                .Include(p => p.Category)
                .Include(p => p.Brand)
                .Where(p => recommendedIds.Contains(p.Id))
                .Select(p => new
                {
                    _id = p.Id,
                    title = p.Title,
                    price = p.Price,
                    priceAfterDiscount = p.PriceAfterDiscount,
                    imageCover = p.ImageCover,
                    ratingsAverage = p.RatingsAverage,
                    category = p.Category.Name,
                    brand = p.Brand.Name
                })
                .ToListAsync();

            return new
            {
                status = "success",
                source = "ai",
                data = recommendedProducts
            };
        }

        // Fallback لو Groq فشل
        private async Task<object> GetFallbackRecommendations(int currentProductId, int categoryId)
        {
            var products = await _context.Products
                .Include(p => p.Category)
                .Include(p => p.Brand)
                .Where(p => p.CategoryId == categoryId && p.Id != currentProductId)
                .OrderByDescending(p => p.RatingsAverage)
                .Take(4)
                .Select(p => new
                {
                    _id = p.Id,
                    title = p.Title,
                    price = p.Price,
                    priceAfterDiscount = p.PriceAfterDiscount,
                    imageCover = p.ImageCover,
                    ratingsAverage = p.RatingsAverage,
                    category = p.Category.Name,
                    brand = p.Brand.Name
                })
                .ToListAsync();

            return new
            {
                status = "success",
                source = "fallback",
                data = products
            };
        }
    }
}