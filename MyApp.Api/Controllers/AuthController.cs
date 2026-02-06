using Microsoft.AspNetCore.Mvc;
using MyApp.Application.DTOs;
using MyApp.Application.Interfaces;

namespace MyApp.Api.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {
        private readonly IJwtTokenService _jwtService;

        public AuthController(IJwtTokenService jwtService)
        {
            _jwtService = jwtService;
        }

        [HttpPost("login")]
        public IActionResult Login(LoginRequestDto dto)
        {
            // 🔴 DEMO LOGIN (replace with DB check later)
            if (string.IsNullOrEmpty(dto.Name) || string.IsNullOrEmpty(dto.Email))
            {
                return BadRequest(new { message = "Name and Email are required" });
            }

            // Example role logic
            var role = dto.Email.EndsWith("@admin.com") ? "User" : "Admin";

            var token = _jwtService.GenerateToken(dto.Name, dto.Email, role);

            return Ok(new
            {
                message = "Login successful",
                token = token.Token,
                expiresAt = token.Expiration,
                role
            });
        }
    }
}
