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
                var token = _userService.Login(request.Login, request.Password);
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
            var normalizedCpfCnpj = NormalizeCpfCnpj(request.CpfCnpj ?? string.Empty);

            var emailExists = _context.Users.Any(u => u.Email.ToLower() == request.Email.ToLower());
            if (emailExists)
            {
                return BadRequest(new { message = "Este e-mail ja esta cadastrado." });
            }

            var cpfExists = _context.Users.Any(u =>
                u.CpfCnpj != null &&
                u.CpfCnpj
                    .Replace(".", string.Empty)
                    .Replace("-", string.Empty)
                    .Replace("/", string.Empty)
                    .Replace(" ", string.Empty)
                    .Replace("(", string.Empty)
                    .Replace(")", string.Empty) == normalizedCpfCnpj);
            if (cpfExists)
            {
                return BadRequest(new { message = "Este CPF/CNPJ ja esta cadastrado." });
            }

            var user = new User
            {
                Id = Guid.NewGuid(),
                Email = request.Email.Trim(),
                CpfCnpj = request.CpfCnpj?.Trim(),
                Nome = request.Nome?.Trim(),
                Telefone = request.Telefone?.Trim(),
                Senha = request.Senha,
                Sexo = request.Sexo?.Trim(),
                Ativo = request.Ativo,
                DataAtualizacao = DateTime.UtcNow
            };

            _context.Users.Add(user);
            _context.SaveChanges();

            return Ok(user);
        }

        public class LoginRequest
        {
            public string Login { get; set; } = string.Empty;
            public string Password { get; set; } = string.Empty;
        }

        public class CreateUserRequest
        {
            public string Email { get; set; } = string.Empty;
            public string? CpfCnpj { get; set; }
            public string? Nome { get; set; }
            public string? Telefone { get; set; }
            public string Senha { get; set; } = string.Empty;
            public string? Sexo { get; set; }
            public bool Ativo { get; set; } = true;
        }

        private static string NormalizeCpfCnpj(string value)
        {
            return new string(value.Where(char.IsDigit).ToArray());
        }

    }

    
}
