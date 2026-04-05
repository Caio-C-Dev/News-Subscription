using Microsoft.AspNetCore.Mvc;
using News.Data;
using News.Domain.Entities;
using News.Models.ViewModels;
using BCrypt.Net;

namespace News.Controllers
{
    public class AccountController : Controller
    {
        private readonly AppDbContext _context;

        public AccountController(AppDbContext context)
        {
            _context = context;
        }

        // ─── LOGIN ────────────────────────────────────────────────────────────

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Login(LoginViewModel model)
        {
            HttpContext.Session.Remove("LoggedUserId");
            HttpContext.Session.Remove("LoggedUser");

            if (!ModelState.IsValid)
                return View(model);

            // Busca o usuário ativo no banco pelo e-mail ou CPF/CNPJ
            var user = GetActiveUserByLogin(model.Login);

            if (user is null || !VerifyPassword(model.Password, user.Senha))
            {
                TempData["ErrorMessage"] = "Login ou senha inválidos.";
                ModelState.AddModelError(string.Empty, "Login ou senha inválidos.");
                return View(model);
            }

            if (!IsBcryptHash(user.Senha))
            {
                user.Senha = BCrypt.Net.BCrypt.HashPassword(model.Password);
                _context.SaveChanges();
            }

            HttpContext.Session.SetString("LoggedUserId", user.Id.ToString());
            HttpContext.Session.SetString("LoggedUser", user.Email ?? user.CpfCnpj ?? string.Empty);
            TempData["UserEmail"] = user.Email ?? user.CpfCnpj;

            return RedirectToAction(nameof(Contratar));
        }

        // ─── CADASTRO ─────────────────────────────────────────────────────────

        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var email = model.Email.Trim();
            var normalizedCpfCnpj = NormalizeCpfCnpj(model.CpfCnpj.Trim());

            // Verifica duplicidade de e-mail
            if (_context.Users.Any(u => u.Email.ToLower() == email.ToLower()))
            {
                ModelState.AddModelError(nameof(model.Email), "Este e-mail já está cadastrado.");
                return View(model);
            }

            // Verifica duplicidade de CPF/CNPJ
            if (_context.Users.Any(u =>
                    u.CpfCnpj != null &&
                    u.CpfCnpj.Replace(".", string.Empty)
                            .Replace("-", string.Empty)
                            .Replace("/", string.Empty)
                            .Replace(" ", string.Empty)
                            .Replace("(", string.Empty)
                            .Replace(")", string.Empty) == normalizedCpfCnpj))
            {
                ModelState.AddModelError(nameof(model.CpfCnpj), "Este CPF/CNPJ já está cadastrado.");
                return View(model);
            }

            // Salva senha com hash BCrypt (nunca em texto puro)
            var user = new User
            {
                Id = Guid.NewGuid(),
                Email = email,
                CpfCnpj = model.CpfCnpj.Trim(),
                Nome = model.Nome.Trim(),
                Telefone = model.Telefone?.Trim(),
                Senha = BCrypt.Net.BCrypt.HashPassword(model.Senha), // <-- HASH
                Sexo = model.Sexo?.Trim(),
                Ativo = true,
                DataAtualizacao = DateTime.UtcNow
            };

            _context.Users.Add(user);
            _context.SaveChanges();

            TempData["SuccessMessage"] = "Usuário cadastrado com sucesso. Faça login para continuar.";
            return RedirectToAction(nameof(Login));
        }

        // ─── ÁREA PROTEGIDA ───────────────────────────────────────────────────

        [HttpGet]
        public IActionResult Contratar()
        {
            var loggedUserId = HttpContext.Session.GetString("LoggedUserId");

            if (string.IsNullOrWhiteSpace(loggedUserId) || !Guid.TryParse(loggedUserId, out var userId))
                return RedirectToAction(nameof(Login));

            var user = _context.Users.FirstOrDefault(u => u.Ativo && u.Id == userId);
            if (user is null)
            {
                HttpContext.Session.Remove("LoggedUserId");
                HttpContext.Session.Remove("LoggedUser");
                return RedirectToAction(nameof(Login));
            }

            ViewBag.UserEmail = user.Email;
            ViewBag.UserName = user.Nome;
            return View("Home");
        }

        [HttpGet]
        public IActionResult EditProfile()
        {
            var loggedUserId = HttpContext.Session.GetString("LoggedUserId");
            if (string.IsNullOrWhiteSpace(loggedUserId) || !Guid.TryParse(loggedUserId, out var userId))
                return RedirectToAction(nameof(Login));

            var user = _context.Users.FirstOrDefault(u => u.Ativo && u.Id == userId);
            if (user is null)
                return RedirectToAction(nameof(Login));

            var model = new EditProfileViewModel
            {
                Email = user.Email,
                CpfCnpj = user.CpfCnpj ?? string.Empty,
                Nome = user.Nome ?? string.Empty,
                Telefone = user.Telefone,
                Sexo = user.Sexo
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult EditProfile(EditProfileViewModel model)
        {
            var loggedUserId = HttpContext.Session.GetString("LoggedUserId");
            if (string.IsNullOrWhiteSpace(loggedUserId) || !Guid.TryParse(loggedUserId, out var userId))
                return RedirectToAction(nameof(Login));

            if (!ModelState.IsValid)
                return View(model);

            var user = _context.Users.FirstOrDefault(u => u.Ativo && u.Id == userId);
            if (user is null)
                return RedirectToAction(nameof(Login));

            var email = model.Email.Trim();
            var normalizedCpfCnpj = NormalizeCpfCnpj(model.CpfCnpj.Trim());

            if (_context.Users.Any(u => u.Id != userId && u.Email.ToLower() == email.ToLower()))
            {
                ModelState.AddModelError(nameof(model.Email), "Este e-mail já está cadastrado.");
                return View(model);
            }

            if (_context.Users.Any(u => u.Id != userId && u.CpfCnpj != null &&
                    u.CpfCnpj.Replace(".", string.Empty)
                            .Replace("-", string.Empty)
                            .Replace("/", string.Empty)
                            .Replace(" ", string.Empty)
                            .Replace("(", string.Empty)
                            .Replace(")", string.Empty) == normalizedCpfCnpj))
            {
                ModelState.AddModelError(nameof(model.CpfCnpj), "Este CPF/CNPJ já está cadastrado.");
                return View(model);
            }

            user.Email = email;
            user.CpfCnpj = model.CpfCnpj.Trim();
            user.Nome = model.Nome.Trim();
            user.Telefone = model.Telefone?.Trim();
            user.Sexo = model.Sexo?.Trim();
            if (!string.IsNullOrWhiteSpace(model.Senha))
            {
                user.Senha = BCrypt.Net.BCrypt.HashPassword(model.Senha);
            }
            user.DataAtualizacao = DateTime.UtcNow;

            _context.SaveChanges();
            TempData["SuccessMessage"] = "Cadastro atualizado com sucesso.";
            return RedirectToAction(nameof(Contratar));
        }

        [HttpGet]
        public IActionResult Donate()
        {
            var loggedUserId = HttpContext.Session.GetString("LoggedUserId");
            if (string.IsNullOrWhiteSpace(loggedUserId) || !Guid.TryParse(loggedUserId, out var userId))
                return RedirectToAction(nameof(Login));

            var user = _context.Users.FirstOrDefault(u => u.Ativo && u.Id == userId);
            if (user is null)
                return RedirectToAction(nameof(Login));

            ViewBag.UserEmail = user.Email;
            ViewBag.UserName = user.Nome;
            return View();
        }

        [HttpGet]
        public IActionResult Home() => RedirectToAction(nameof(Contratar));

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction(nameof(Login));
        }

        private User? GetActiveUserByLogin(string login)
        {
            var normalizedLogin = login.Trim().ToLower();
            var normalizedCpfCnpj = NormalizeCpfCnpj(login);
            var isCpfCnpj = normalizedCpfCnpj.Length == 11 || normalizedCpfCnpj.Length == 14;

            return _context.Users.FirstOrDefault(u =>
                u.Ativo &&
                ((u.Email != null && u.Email.ToLower() == normalizedLogin) ||
                 (isCpfCnpj && u.CpfCnpj != null &&
                  u.CpfCnpj.Replace(".", string.Empty)
                          .Replace("-", string.Empty)
                          .Replace("/", string.Empty)
                          .Replace(" ", string.Empty)
                          .Replace("(", string.Empty)
                          .Replace(")", string.Empty) == normalizedCpfCnpj)));
        }

        private static string NormalizeCpfCnpj(string value) =>
            new string(value.Where(char.IsDigit).ToArray());

        private static bool IsBcryptHash(string? hash)
        {
            if (string.IsNullOrWhiteSpace(hash))
                return false;

            return hash.StartsWith("$2a$") || hash.StartsWith("$2b$") || hash.StartsWith("$2y$") || hash.StartsWith("$2x$");
        }

        private static bool VerifyPassword(string password, string? storedPassword)
        {
            if (string.IsNullOrWhiteSpace(storedPassword))
                return false;

            if (IsBcryptHash(storedPassword))
                return BCrypt.Net.BCrypt.Verify(password, storedPassword);

            return password == storedPassword;
        }
    }
}