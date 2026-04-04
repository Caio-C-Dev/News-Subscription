using Microsoft.AspNetCore.Mvc;
using News.Application.Interface;
using News.Data;
using News.Domain.Entities;
using News.Models.ViewModels;

namespace News.Controllers
{
    public class AccountController : Controller
    {
        private readonly IUserService _userService;
        private readonly AppDbContext _context;

        public AccountController(IUserService userService, AppDbContext context)
        {
            _userService = userService;
            _context = context;
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Login(LoginViewModel model)
        {
            HttpContext.Session.Remove("LoggedUser");

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            try
            {
                _userService.Login(model.Login, model.Password);
                HttpContext.Session.SetString("LoggedUser", model.Login.Trim());
                TempData["UserEmail"] = model.Login.Trim();
                return RedirectToAction(nameof(Contratar));
            }
            catch (Exception ex)
            {
                HttpContext.Session.Remove("LoggedUser");
                ModelState.AddModelError(string.Empty, ex.Message);
                return View(model);
            }
        }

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
            {
                return View(model);
            }

            var email = model.Email.Trim();
            var cpfCnpj = model.CpfCnpj.Trim();
            var normalizedCpfCnpj = NormalizeCpfCnpj(cpfCnpj);

            var userExists = _context.Users.Any(u => u.Email.ToLower() == email.ToLower());
            if (userExists)
            {
                ModelState.AddModelError(nameof(model.Email), "Este e-mail ja esta cadastrado.");
                return View(model);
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
                ModelState.AddModelError(nameof(model.CpfCnpj), "Este CPF/CNPJ ja esta cadastrado.");
                return View(model);
            }

            var user = new User
            {
                Id = Guid.NewGuid(),
                Email = email,
                CpfCnpj = cpfCnpj,
                Nome = model.Nome.Trim(),
                Telefone = model.Telefone?.Trim(),
                Senha = model.Senha,
                Sexo = model.Sexo?.Trim(),
                Ativo = model.Ativo,
                DataAtualizacao = DateTime.UtcNow
            };

            _context.Users.Add(user);
            _context.SaveChanges();

            TempData["SuccessMessage"] = "Usuario cadastrado com sucesso. Faça login para continuar.";
            return RedirectToAction(nameof(Login));
        }

        [HttpGet]
        public IActionResult Contratar()
        {
            var loggedUser = HttpContext.Session.GetString("LoggedUser");
            if (string.IsNullOrWhiteSpace(loggedUser))
            {
                return RedirectToAction(nameof(Login));
            }

            var user = GetActiveUserByLogin(loggedUser);
            if (user is null)
            {
                HttpContext.Session.Remove("LoggedUser");
                return RedirectToAction(nameof(Login));
            }

            ViewBag.UserEmail = user.Email;
            return View("Home");
        }

        [HttpGet]
        public IActionResult Home()
        {
            return RedirectToAction(nameof(Contratar));
        }

        private User? GetActiveUserByLogin(string login)
        {
            var normalizedLogin = login.Trim().ToLower();
            var normalizedCpfCnpj = NormalizeCpfCnpj(login);
            var canUseCpfCnpj = normalizedCpfCnpj.Length == 11 || normalizedCpfCnpj.Length == 14;

            return _context.Users.FirstOrDefault(u =>
                u.Ativo &&
                ((u.Email != null && u.Email.ToLower() == normalizedLogin) ||
                (canUseCpfCnpj && u.CpfCnpj != null &&
                 u.CpfCnpj
                    .Replace(".", string.Empty)
                    .Replace("-", string.Empty)
                    .Replace("/", string.Empty)
                    .Replace(" ", string.Empty)
                    .Replace("(", string.Empty)
                    .Replace(")", string.Empty) == normalizedCpfCnpj)));
        }

        private static string NormalizeCpfCnpj(string value)
        {
            return new string(value.Where(char.IsDigit).ToArray());
        }
    }
}
