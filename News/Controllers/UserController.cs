using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;
using News.Application.Interface;
using News.Data;
using News.Domain.Entities;

namespace News.Controllers
{
    
    [ApiController]
    [Route("api/[controller]")]
    public class UserController : ControllerBase
    {
        private readonly IUserService _userService;
        private readonly AppDbContext _context;

        public UserController(IUserService userService, AppDbContext context)
        {
            _userService = userService;
            _context = context;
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

        [HttpPost("createUser")]
        public IActionResult CreateUser([FromBody] CreateUserRequest request)
        {
            var user = new User
            {
                Id = Guid.NewGuid(),
                Email = request.Email
            };

            _context.Users.Add(user);
            _context.SaveChanges();

            return Ok(user);
        }

        public class CreateUserRequest
        {
            public string Email { get; set; }
        }

    }

    
}
