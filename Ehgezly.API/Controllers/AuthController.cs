using Ehgezly.Application.DTOs.Identity;
using Ehgezly.Application.Interfaces.Iserv;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Ehgezly.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }
        [HttpGet("login")]
        public async Task<IActionResult> Login([FromQuery] string email, [FromQuery] string password)
        {
            try
            {
                var result = await _authService.LoginAsync(new LoginDto
                {
                    Email = email,
                    Password = password
                });
                return Ok(result);
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
        [HttpGet("register")]
        public async Task<IActionResult> Register([FromQuery] string email, [FromQuery] string password, [FromQuery] string fullName, [FromQuery] string phoneNumber , [FromQuery] string userName)
        {
            try
            {
                var result = await _authService.RegisterAsync(new RegisterDto
                {
                    Email = email,
                    Password = password,
                    FullName = fullName,
                    PhoneNumber = phoneNumber,
                    UserName = userName,

                });
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

    }
}
