using FreshCart.API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace FreshCart.API.Controllers
{
    [ApiController]
    [Route("api/v1/cart")]
    [Authorize]
    public class CartController : ControllerBase
    {
        private readonly CartService _cartService;


        public CartController(CartService cartService)
        {
            _cartService = cartService;
        }

        private int GetUserId() =>
            int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        [HttpPost]
        public async Task<IActionResult> AddToCart([FromBody] dynamic body)
        {
            int productId = (int)body.GetProperty("productId").GetInt32();
            var result = await _cartService.AddToCartAsync(GetUserId(), productId);
            return Ok(result);
        }

        [HttpGet]
        public async Task<IActionResult> GetCart()
        {
            var result = await _cartService.GetCartAsync(GetUserId());
            if (result == null) return Ok(new { status = "success", numOfCartItems = 0, data = new { products = new List<object>(), totalCartPrice = 0 } });
            return Ok(result);
        }

        [HttpPut("{productId}")]
        public async Task<IActionResult> UpdateCart(int productId, [FromBody] dynamic body)
        {
            int count = (int)body.GetProperty("count").GetInt32();
            var result = await _cartService.UpdateCartAsync(GetUserId(), productId, count);
            if (result == null) return NotFound();
            return Ok(result);
        }

        [HttpDelete("{productId}")]
        public async Task<IActionResult> RemoveFromCart(int productId)
        {
            var result = await _cartService.RemoveFromCartAsync(GetUserId(), productId);
            if (result == null) return NotFound();
            return Ok(result);
        }

        [HttpDelete]
        public async Task<IActionResult> ClearCart()
        {
            await _cartService.ClearCartAsync(GetUserId());
            return Ok(new { status = "success", message = "Cart cleared" });
        }
    }
}
