using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SimpleQuiz.Application.Features.Auth.DTOs;
using SimpleQuiz.Application.Features.Auth.Interfaces;
using System.Security.Claims;
using System.IdentityModel.Tokens.Jwt;

namespace SimpleQuiz.API.Controllers {
    [ApiController]
    [Route("api/auth")]
    public class AuthController : ControllerBase {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService) {
            _authService = authService;
        }

        // POST /api/auth/register
        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterDto dto) {
            var result = await _authService.RegisterAsync(dto);
            return Ok(result);
        }

        // POST /api/auth/login
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto dto) {
            var result = await _authService.LoginAsync(dto);
            return Ok(result);
        }

        // GET /api/auth/me
        [HttpGet("me")]
        [Authorize]
        public async Task<IActionResult> GetProfile() {
            var userId = User.FindFirstValue("uid") ?? User.FindFirstValue(JwtRegisteredClaimNames.Sub);
            if (string.IsNullOrEmpty(userId))
                return Unauthorized("User ID not found in token");

            var result = await _authService.GetProfileAsync(userId);
            return Ok(result);
        }

        // PUT /api/auth/me
        [HttpPut("me")]
        [Authorize]
        public async Task<IActionResult> UpdateProfile([FromBody] UpdateProfileDto dto) {
            var userId = User.FindFirstValue("uid") ?? User.FindFirstValue(JwtRegisteredClaimNames.Sub);
            if (string.IsNullOrEmpty(userId))
                return Unauthorized("User ID not found in token");

            await _authService.UpdateProfileAsync(userId, dto);
            return NoContent();
        }

        // PUT /api/auth/change-password
        [HttpPut("change-password")]
        [Authorize]
        public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordDto dto) {
            var userId = User.FindFirstValue("uid") ?? User.FindFirstValue(JwtRegisteredClaimNames.Sub);
            if (string.IsNullOrEmpty(userId))
                return Unauthorized("User ID not found in token");

            await _authService.ChangePasswordAsync(userId, dto);
            return NoContent();
        }
    }
}