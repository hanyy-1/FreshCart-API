using FreshCart.API.DTOs.Auth;
using FreshCart.API.Services;
using Microsoft.AspNetCore.Mvc;

namespace FreshCart.API.Controllers
{
    [ApiController]
    [Route("api/v1/auth")]
    public class AuthController : ControllerBase
    {
        private readonly AuthService _authService;

        public AuthController(AuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("signup")]
        public async Task<IActionResult> Register(RegisterDto dto)
        {
            var token = await _authService.RegisterAsync(dto);
            if (token == null)
                return BadRequest(new { message = "Email already exists" });

            return Ok(new { token });
        }

        [HttpPost("signin")]
        public async Task<IActionResult> Login(LoginDto dto)
        {
            var token = await _authService.LoginAsync(dto);
            if (token == null)
                return Unauthorized(new { message = "Invalid email or password" });

            return Ok(new { token });
        }

        [HttpPost("forgotPasswords")]
        public async Task<IActionResult> ForgetPassword(ForgetPasswordDto dto)
        {
            var result = await _authService.ForgetPasswordAsync(dto);
            if (!result)
                return NotFound(new { message = "Email not found" });

            return Ok(new { message = "Reset code sent" });
        }

        [HttpPost("verifyResetCode")]
        public async Task<IActionResult> VerifyResetCode([FromQuery] string email, VerifyResetCodeDto dto)
        {
            var result = await _authService.VerifyResetCodeAsync(email, dto);
            if (!result)
                return BadRequest(new { message = "Invalid reset code" });

            return Ok(new { message = "Reset code verified" });
        }

        [HttpPut("resetPassword")]
        public async Task<IActionResult> ResetPassword(ResetPasswordDto dto)
        {
            var result = await _authService.ResetPasswordAsync(dto);
            if (!result)
                return BadRequest(new { message = "Invalid request" });

            return Ok(new { message = "Password reset successfully" });
        }
    }
}