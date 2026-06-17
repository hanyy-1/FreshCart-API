using FreshCart.API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace FreshCart.API.Controllers
{
    [ApiController]
    [Route("api/v1/orders")]
    [Authorize]
    public class OrdersController : ControllerBase
    {
        private readonly OrderService _orderService;

        public OrdersController(OrderService orderService)
        {
            _orderService = orderService;
        }

        private int GetUserId() =>
            int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        [HttpPost("{cartId}")]
        public async Task<IActionResult> CreateCashOrder(int cartId)
        {
            var result = await _orderService.CreateCashOrderAsync(GetUserId(), cartId);
            if (result == null)
                return BadRequest(new { message = "Cart is empty or not found" });
            return Ok(result);
        }

        [HttpGet("user/{userId}")]
        public async Task<IActionResult> GetUserOrders(int userId)
        {
            var result = await _orderService.GetUserOrdersAsync(userId);
            return Ok(result);
        }
    }
}
