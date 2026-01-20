using Dev1proj.Dtos;
using Dev1proj.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Dev1proj.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly AuthService _authService;
        public AuthController(AuthService authService)
        {
            _authService = authService;
        }
        [HttpPost("login")]
        public IActionResult Login(LoginRequestDto request)
        {
            var result = _authService.Login(request);
            if (result == null)
                return Unauthorized("Invalid credentials");
            return Ok(result);
        }
    }
}
