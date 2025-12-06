using Microsoft.AspNetCore.Mvc;
using UserPortalValidationsExample.Models;
using UserPortalValidationsExample.Services;

namespace UserPortalValidationsExample.Controllers
{
    public class AccountController : Controller
    {
        private readonly IUserService _userService;

        public AccountController(IUserService userService)
        {
            _userService = userService;
        }

        // -----------------------
        // DASHBOARD – Shows all users
        // -----------------------
        public IActionResult Dashboard()
        {
            var userId = HttpContext.Session.GetInt32("UserId");

            if (userId == null)
                return RedirectToAction("Login", "Home"); // FIXED

            var users = _userService.GetAllUsers();
            return View(users);   // Views/Account/Dashboard.cshtml
        }

        // -----------------------
        // CREATE USER (GET)
        // -----------------------
        public IActionResult Create()
        {
            return View();  // Views/Account/Create.cshtml
        }

        // -----------------------
        // CREATE USER (POST)
        // -----------------------
        [HttpPost]
        public IActionResult Create(User model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var result = _userService.CreateUser(model);

            ViewBag.Message = result ?
                "User created successfully!" :
                "Error creating user";

            return PartialView("_SuccessPopup");  // Views/Account/_SuccessPopup.cshtml
        }

        // -----------------------
        // EDIT USER (GET)
        // -----------------------
        public IActionResult Edit(int id)
        {
            var user = _userService.GetUserById(id);
            if (user == null) return NotFound();

            return View(user);  // Views/Account/Edit.cshtml
        }

        // -----------------------
        // EDIT USER (POST)
        // -----------------------
        [HttpPost]
        public IActionResult Edit(User model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var result = _userService.UpdateUser(model);

            ViewBag.Message = result ?
                "User updated successfully!" :
                "Error updating user";

            return PartialView("_SuccessPopup");
        }

        // -----------------------
        // DELETE USER (GET)
        // -----------------------
        public IActionResult Delete(int id)
        {
            var user = _userService.GetUserById(id);
            if (user == null) return NotFound();

            return View(user); // Views/Account/Delete.cshtml
        }

        // -----------------------
        // DELETE USER (POST)
        // -----------------------
        [HttpPost]
        public IActionResult DeleteConfirmed(int id)
        {
            var result = _userService.DeleteUser(id);

            ViewBag.Message = result ?
                "User deleted successfully!" :
                "Error deleting user";

            return PartialView("_SuccessPopup");
        }
    }
}
