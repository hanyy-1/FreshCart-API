using System.Text;
using System.Text.Json;
using FreshCart.API.Data;
using Microsoft.EntityFrameworkCore;

namespace FreshCart.API.Services
{
    public class AIService
    {
        private readonly IConfiguration _config;
        private readonly AppDbContext _context;
        private readonly HttpClient _httpClient;

        public AIService(IConfiguration config, AppDbContext context, IHttpClientFactory httpClientFactory)
        {
            _config = config;
            _context = context;
            _httpClient = httpClientFactory.CreateClient();
        }

        private async Task<string> AskGroq(string prompt)
        {
            var apiKey = _config["GroqApiKey"];
            var url = "https://api.groq.com/openai/v1/chat/completions";

            _httpClient.DefaultRequestHeaders.Clear();
            _httpClient.DefaultRequestHeaders.Add("Authorization", $"Bearer {apiKey}");

            var body = new
            {
                model = "llama3-8b-8192",
                messages = new[]
                {
                    new { role = "user", content = prompt }
                },
                temperature = 0.3
            };

            var json = JsonSerializer.Serialize(body);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var response = await _httpClient.PostAsync(url, content);
            var responseText = await response.Content.ReadAsStringAsync();

            try
            {
                using var doc = JsonDocument.Parse(responseText);
                return doc.RootElement
                    .GetProperty("choices")[0]
                    .GetProperty("message")
                    .GetProperty("content")
                    .GetString() ?? "No response";
            }
            catch
            {
                return "Error parsing response";
            }
        }

        public async Task<object> SmartSearchAsync(string query)
        {
            var products = await _context.Products
                .Include(p => p.Category)
                .Include(p => p.Brand)
                .ToListAsync();

            var productsList = string.Join("\n", products.Select(p =>
                $"ID:{p.Id} | Title:{p.Title} | Category:{p.Category.Name} | Price:{p.Price}"));

            var prompt = $@"You are a smart product search assistant.
User is searching for: ""{query}""
Available products:
{productsList}

Return ONLY a JSON array of product IDs that match. Example: [1, 3, 5]
If no match, return: []
Return ONLY the JSON array, nothing else.";

            var result = await AskGroq(prompt);
            result = result.Trim().Replace("```json", "").Replace("```", "").Trim();

            try
            {
                var ids = JsonSerializer.Deserialize<List<int>>(result) ?? new List<int>();
                var matchedProducts = products
                    .Where(p => ids.Contains(p.Id))
                    .Select(p => new
                    {
                        id = p.Id,
                        title = p.Title,
                        price = p.Price,
                        imageCover = p.ImageCover,
                        categoryName = p.Category.Name,
                        ratingsAverage = p.RatingsAverage,
                        description = p.Description
                    }).ToList();

                return new { status = "success", query, results = matchedProducts.Count, data = matchedProducts };
            }
            catch
            {
                return new { status = "success", query, results = 0, data = new List<object>() };
            }
        }

        public async Task<object> GetRecommendationsAsync(int userId)
        {
            var wishlistItems = await _context.WishlistItems
                .Include(w => w.Product).ThenInclude(p => p.Category)
                .Where(w => w.UserId == userId)
                .ToListAsync();

            var orderItems = await _context.Orders
                .Include(o => o.OrderItems).ThenInclude(i => i.Product).ThenInclude(p => p.Category)
                .Where(o => o.UserId == userId)
                .SelectMany(o => o.OrderItems)
                .ToListAsync();

            var allProducts = await _context.Products
                .Include(p => p.Category)
                .ToListAsync();

            var userHistory = string.Join(", ", wishlistItems.Select(w => w.Product.Title)
                .Concat(orderItems.Select(o => o.Product.Title)));

            if (string.IsNullOrEmpty(userHistory))
                userHistory = "No purchase history";

            var productsList = string.Join("\n", allProducts.Select(p =>
                $"ID:{p.Id} | Title:{p.Title} | Category:{p.Category.Name} | Price:{p.Price}"));

            var prompt = $@"You are a product recommendation engine.
User history: {userHistory}
Available products:
{productsList}

Recommend 4 products based on user history.
Return ONLY a JSON array of IDs. Example: [2, 5, 8, 11]
Return ONLY the JSON array, nothing else.";

            var result = await AskGroq(prompt);
            result = result.Trim().Replace("```json", "").Replace("```", "").Trim();

            try
            {
                var ids = JsonSerializer.Deserialize<List<int>>(result) ?? new List<int>();
                var recommended = allProducts
                    .Where(p => ids.Contains(p.Id))
                    .Select(p => new
                    {
                        id = p.Id,
                        title = p.Title,
                        price = p.Price,
                        imageCover = p.ImageCover,
                        categoryName = p.Category.Name,
                        ratingsAverage = p.RatingsAverage
                    }).ToList();

                return new { status = "success", data = recommended };
            }
            catch
            {
                return new { status = "success", data = new List<object>() };
            }
        }

        public async Task<object> ChatAsync(string message, int userId)
        {
            var products = await _context.Products
                .Include(p => p.Category)
                .Take(20)
                .ToListAsync();

            var productsList = string.Join("\n", products.Select(p =>
                $"- {p.Title} ({p.Category.Name}): {p.Price} EGP"));

            var prompt = $@"You are a helpful shopping assistant for FreshCart e-commerce store.
Available products:
{productsList}

Customer message: ""{message}""

Reply helpfully and concisely (max 3 sentences).";

            var reply = await AskGroq(prompt);
            return new { status = "success", message = reply };
        }
    }
}