using FreshCart.API.DTOs.User;
using FreshCart.API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace FreshCart.API.Controllers
{
    [ApiController]
    [Route("api/v1/users")]
    [Authorize]
    public class UsersController : ControllerBase
    {
        private readonly UserService _userService;

        public UsersController(UserService userService)
        {
            _userService = userService;
        }

        private int GetUserId() =>
            int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        [HttpGet("profile")]
        public async Task<IActionResult> GetProfile()
        {
            var profile = await _userService.GetProfileAsync(GetUserId());
            if (profile == null)
                return NotFound(new { message = "User not found" });

            return Ok(new { status = "success", data = profile });
        }

        [HttpPut("profile")]
        public async Task<IActionResult> UpdateProfile([FromBody] UpdateProfileDto dto)
        {
            var profile = await _userService.UpdateProfileAsync(GetUserId(), dto);
            if (profile == null)
                return NotFound(new { message = "User not found" });

            return Ok(new { status = "success", message = "Profile updated successfully", data = profile });
        }
    }
}
