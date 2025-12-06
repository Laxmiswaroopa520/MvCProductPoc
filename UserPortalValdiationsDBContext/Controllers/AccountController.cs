using Microsoft.AspNetCore.Mvc;
using System.Linq;
using UserPortalValdiationsDBContext.Interfaces;
using UserPortalValdiationsDBContext.Models;
using UserPortalValdiationsDBContext.ViewModels;

namespace UserPortalValdiationsDBContext.Controllers
{
    public class AccountController : Controller
    {
        private readonly IAccountService _accountService;

        public AccountController(IAccountService accountService)
        {
            _accountService = accountService;
        }

        // ======================
        // Register (GET)
        // ======================
        public IActionResult Register()
        {
            return View();
        }

        // ======================
        // Register (POST)
        // ======================
        [HttpPost]
        public IActionResult Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            // Check if email already exists
            if (_accountService.IsEmailExists(model.Email))
            {
                ModelState.AddModelError("Email", "Email already exists.");
                return View(model);
            }

            // Check username exists
            if (_accountService.IsUsernameExists(model.Username))
            {
                ModelState.AddModelError("Username", "Username already exists.");
                return View(model);
            }

            var user = new User
            {
                Username = model.Username,
                Email = model.Email,
                Password = model.Password,
                Age = model.Age,
                Phone = model.Phone
            };

            _accountService.RegisterUser(user);

            return RedirectToAction("Login");
        }

        // ======================
        // Login (GET)
        // ======================
        public IActionResult Login()
        {
            return View();
        }

        // ======================
        // Login (POST)
        // ======================
        [HttpPost]
        public IActionResult Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var user = _accountService.Login(model.Username, model.Password);

            if (user == null)
            {
                ModelState.AddModelError("", "Invalid username or password.");
                return View(model);
            }

            // For now no authentication cookie (simple POC)
            return RedirectToAction("Index", "Dashboard");
        }
    }
}
