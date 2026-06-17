using FreshCart.API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace FreshCart.API.Controllers
{
    [ApiController]
    [Route("api/v1/recommendations")]
    [Authorize]
    public class RecommendationController : ControllerBase
    {
        private readonly RecommendationService _recommendationService;

        public RecommendationController(RecommendationService recommendationService)
        {
            _recommendationService = recommendationService;
        }

        // GET /api/v1/recommendations/{productId}
        [HttpGet("{productId}")]
        public async Task<IActionResult> GetRecommendations(int productId)
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (userIdClaim == null)
                return Unauthorized(new { status = "error", message = "Unauthorized" });

            var userId = int.Parse(userIdClaim);
            var result = await _recommendationService.GetRecommendationsAsync(userId, productId);
            return Ok(result);
        }
    }
}