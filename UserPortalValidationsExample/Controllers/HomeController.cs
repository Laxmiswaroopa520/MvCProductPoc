using Microsoft.AspNetCore.Mvc;
using UserPortalValidationsExample.Models;
using UserPortalValidationsExample.Services;

namespace UserPortalValidationsExample.Controllers
{
    public class HomeController : Controller
    {
        private readonly IUserService _userService;

        public HomeController(IUserService userService)
        {
            _userService = userService;
        }

        // LOGIN PAGE (GET)
        public IActionResult Login()
        {
            return View();   // Views/Home/Login.cshtml
        }

        // LOGIN PAGE (POST)
        [HttpPost]
        public IActionResult Login(LoginModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var user = _userService.Login(model.Username, model.Password);

            if (user == null)
            {
                ModelState.AddModelError("", "Invalid login details");
                return View(model);
            }

            HttpContext.Session.SetInt32("UserId", user.Id);
            HttpContext.Session.SetString("Username", user.Username);

            return RedirectToAction("Dashboard", "Account");  // FIXED
        }

        // SIGNUP (GET)
        public IActionResult Signup()
        {
            return View(new SignupModel());  // Views/Home/Signup.cshtml
        }

        // SIGNUP (POST)
        [HttpPost]
        public IActionResult Signup(SignupModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var result = _userService.CreateUser(new User
            {
                Username = model.Username,
                Email = model.Email,
                Password = model.Password
            });

            if (!result)
            {
                ModelState.AddModelError("", "Could not register");
                return View(model);
            }

            return RedirectToAction("Login","Home"); // FIXED
        }

        public IActionResult Registration()
        {
            return View();  // Views/Home/Registration.cshtml
        }

        public IActionResult Contact()
        {
            return View(); // Views/Home/Contact.cshtml
        }
    }
}
