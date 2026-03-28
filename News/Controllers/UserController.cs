using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;
using News.Application.Services.Interface;

namespace News.Controllers
{
    
    [ApiController]
    [Route("api/[controller]")]
    public class UserController : ControllerBase
    {
        private readonly IUserService _userService;

        public UserController(IUserService userService)
        {
            _userService = userService;
        }

        [HttpPost("login")]
        public IActionResult Login([FromBody] LoginRequest request)
        {
            try
            {
                var token = _userService.Login(request.Email, request.Password);
                return Ok(new { Token = token });
            }

            catch (Exception ex)
            {
                return Unauthorized(new {message = ex.Message});
            }

        }

    }

    
}
