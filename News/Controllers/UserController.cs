using Microsoft.AspNetCore.Mvc;
using News.Application.Interface;
using News.Data;
using News.Domain.Entities;
using BCrypt.Net;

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

        // ─── LOGIN (API) ──────────────────────────────────────────────────────

        /// <summary>
        /// Autentica o usuário pelo e-mail ou CPF/CNPJ + senha.
        /// Só retorna token se o usuário existir no banco e estiver ativo.
        /// </summary>
        [HttpPost("login")]
        public IActionResult Login([FromBody] LoginRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Login) || string.IsNullOrWhiteSpace(request.Password))
                return BadRequest(new { message = "Login e senha são obrigatórios." });

            var user = GetActiveUserByLogin(request.Login);

            // Verifica se usuário existe E se a senha bate com o hash salvo
            if (user is null || !BCrypt.Net.BCrypt.Verify(request.Password, user.Senha))
                return Unauthorized(new { message = "Login ou senha inválidos." });

            try
            {
                // _userService.Login pode gerar e retornar um JWT, por exemplo
                var token = _userService.Login(request.Login, request.Password);
                return Ok(new { Token = token });
            }
            catch (Exception ex)
            {
                return Unauthorized(new { message = ex.Message });
            }
        }

        // ─── CRIAR USUÁRIO (API) ──────────────────────────────────────────────

        /// <summary>
        /// Cria um novo usuário salvando a senha com hash BCrypt no banco.
        /// </summary>
        [HttpPost("createUser")]
        public IActionResult CreateUser([FromBody] CreateUserRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Email))
                return BadRequest(new { message = "E-mail é obrigatório." });

            if (string.IsNullOrWhiteSpace(request.Senha))
                return BadRequest(new { message = "Senha é obrigatória." });

            var normalizedCpfCnpj = NormalizeCpfCnpj(request.CpfCnpj ?? string.Empty);

            // Verifica duplicidade de e-mail
            if (_context.Users.Any(u => u.Email.ToLower() == request.Email.ToLower()))
                return BadRequest(new { message = "Este e-mail já está cadastrado." });

            // Verifica duplicidade de CPF/CNPJ
            if (!string.IsNullOrWhiteSpace(normalizedCpfCnpj) &&
                _context.Users.Any(u =>
                    u.CpfCnpj != null &&
                    NormalizeCpfCnpj(u.CpfCnpj) == normalizedCpfCnpj))
            {
                return BadRequest(new { message = "Este CPF/CNPJ já está cadastrado." });
            }

            var user = new User
            {
                Id = Guid.NewGuid(),
                Email = request.Email.Trim(),
                CpfCnpj = request.CpfCnpj?.Trim(),
                Nome = request.Nome?.Trim(),
                Telefone = request.Telefone?.Trim(),
                Senha = BCrypt.Net.BCrypt.HashPassword(request.Senha), // <-- HASH
                Sexo = request.Sexo?.Trim(),
                Ativo = request.Ativo,
                DataAtualizacao = DateTime.UtcNow
            };

            _context.Users.Add(user);
            _context.SaveChanges();

            // Retorna sem expor a senha (nem o hash)
            return Ok(new
            {
                user.Id,
                user.Email,
                user.CpfCnpj,
                user.Nome,
                user.Telefone,
                user.Sexo,
                user.Ativo,
                user.DataAtualizacao
            });
        }

        // ─── HELPERS ─────────────────────────────────────────────────────────

        private User? GetActiveUserByLogin(string login)
        {
            var normalizedLogin = login.Trim().ToLower();
            var normalizedCpfCnpj = NormalizeCpfCnpj(login);
            var isCpfCnpj = normalizedCpfCnpj.Length == 11 || normalizedCpfCnpj.Length == 14;

            return _context.Users.FirstOrDefault(u =>
                u.Ativo &&
                ((u.Email != null && u.Email.ToLower() == normalizedLogin) ||
                 (isCpfCnpj && u.CpfCnpj != null &&
                  NormalizeCpfCnpj(u.CpfCnpj) == normalizedCpfCnpj)));
        }

        private static string NormalizeCpfCnpj(string value) =>
            new string(value.Where(char.IsDigit).ToArray());

        // ─── REQUESTS ────────────────────────────────────────────────────────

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
    }
}