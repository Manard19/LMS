using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using DalilAcademy.Core.Service;
using DalilAcademy.Core.DTOs;

namespace DalilAcademy.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController(IAuthService authService) : ControllerBase
    {
        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginRequestDto request)
        {
            var response = await authService.LoginAsync(request);
            return Ok(response);
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterRequestDto request)
        {
            await authService.RegisterAsync(request);

            return Ok("User registered successfully.");
        }
    }
}