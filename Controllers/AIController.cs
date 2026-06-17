using FreshCart.API.Services;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;

namespace FreshCart.API.Controllers
{
    [ApiController]
    [Route("api/v1/ai")]
    public class AIController : ControllerBase
    {
        private readonly AIService _aiService;

        public AIController(AIService aiService)
        {
            _aiService = aiService;
        }

        [HttpPost("search")]
        public async Task<IActionResult> SmartSearch([FromBody] dynamic body)
        {
            string query = body.GetProperty("query").GetString();
            var result = await _aiService.SmartSearchAsync(query);
            return Ok(result);
        }

        [HttpPost("recommend")]
        [Authorize]
        public async Task<IActionResult> GetRecommendations()
        {
            int userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var result = await _aiService.GetRecommendationsAsync(userId);
            return Ok(result);
        }

        [HttpPost("chat")]
        public async Task<IActionResult> Chat([FromBody] dynamic body)
        {
            string message = body.GetProperty("message").GetString();
            int userId = 0;
            if (User.Identity?.IsAuthenticated == true)
                userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var result = await _aiService.ChatAsync(message, userId);
            return Ok(result);
        }
    }
}
