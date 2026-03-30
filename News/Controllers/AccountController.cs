using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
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
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            try
            {
                _userService.Login(model.Email, model.Password);
                TempData["UserEmail"] = model.Email;
                return RedirectToAction(nameof(Home));
            }
            catch (Exception ex)
            {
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
            var userExists = _context.Users.Any(u => u.Email.ToLower() == email.ToLower());
            if (userExists)
            {
                ModelState.AddModelError(nameof(model.Email), "Este e-mail ja esta cadastrado.");
                return View(model);
            }

            var user = new User
            {
                Id = Guid.NewGuid(),
                Email = email
            };

            _context.Users.Add(user);
            _context.SaveChanges();

            TempData["SuccessMessage"] = "Usuario cadastrado com sucesso. Faça login para continuar.";
            return RedirectToAction(nameof(Login));
        }

        [HttpGet]
        public IActionResult Home()
        {
            ViewBag.UserEmail = TempData["UserEmail"]?.ToString();
            return View();
        }
    }
}
