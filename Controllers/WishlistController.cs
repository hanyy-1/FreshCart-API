using FreshCart.API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace FreshCart.API.Controllers
{
    [ApiController]
    [Route("api/v1/wishlist")]
    [Authorize]
    public class WishlistController : ControllerBase
    {
        private readonly WishlistService _wishlistService;

        public WishlistController(WishlistService wishlistService)
        {
            _wishlistService = wishlistService;
        }

        private int GetUserId() =>
            int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        [HttpPost]
        public async Task<IActionResult> AddToWishlist([FromBody] dynamic body)
        {
            int productId = (int)body.GetProperty("productId").GetInt32();
            var result = await _wishlistService.AddToWishlistAsync(GetUserId(), productId);
            return Ok(result);
        }

        [HttpGet]
        public async Task<IActionResult> GetWishlist()
        {
            var result = await _wishlistService.GetWishlistAsync(GetUserId());
            return Ok(result);
        }

        [HttpDelete("{productId}")]
        public async Task<IActionResult> RemoveFromWishlist(int productId)
        {
            var result = await _wishlistService.RemoveFromWishlistAsync(GetUserId(), productId);
            return Ok(result);
        }
    }
}
