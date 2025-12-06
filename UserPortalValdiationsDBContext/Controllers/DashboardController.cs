using Microsoft.AspNetCore.Mvc;
using UserPortalValdiationsDBContext.Interfaces;
using UserPortalValdiationsDBContext.Models;
using UserPortalValdiationsDBContext.Services;

namespace UserPortalValdiationsDBContext.Controllers
{
    public class DashboardController : Controller
    {
        private readonly IUserService _userService;
        private readonly IAddressService _addressService;
       

        public DashboardController(
            IUserService userService,
            IAddressService addressService
            )
        {
            _userService = userService;
            _addressService = addressService;
          
        }

        // Dashboard
        public IActionResult Index()
        {
            var users = _userService.GetAllUsers();
            
            return View(users);
        }

        // Edit user
        public IActionResult Edit(int id)
        {
            var user = _userService.GetUserById(id);
            if (user == null) return NotFound();
            return View(user);
        }

        [HttpPost]
        public IActionResult Edit(User user)
        {
            if (!ModelState.IsValid) return View(user);
            _userService.UpdateUser(user);
            return RedirectToAction("Index");
        }

        public IActionResult Delete(int id)
        {
            _userService.DeleteUser(id);
            return RedirectToAction("Index");
        }

        // Address
        public IActionResult AddAddress(int userId)
        {
            var addr = new Address { UserId = userId };
            return View(addr);
        }

        [HttpPost]
        public IActionResult AddAddress(Address model)
        {
            if (!ModelState.IsValid) return View(model);

            _addressService.AddAddress(model);
            TempData["msg"] = "Address added successfully!";
            return RedirectToAction("UserAddresses", new { userId = model.UserId });
        }

        public IActionResult EditAddress(int id)
        {
            var addr = _addressService.GetAddressById(id);
            if (addr == null) return NotFound();
            return View(addr);
        }

        [HttpPost]
        public IActionResult EditAddress(Address model)
        {
            if (!ModelState.IsValid) return View(model);
            _addressService.UpdateAddress(model);
            return RedirectToAction("Index");
        }

        public IActionResult DeleteAddress(int id)
        {
            _addressService.DeleteAddress(id);
            return RedirectToAction("Index");
        }

        public IActionResult UserAddresses(int userId)
        {
            var addresses = _addressService.GetAddressesByUserId(userId);
            ViewBag.UserId = userId;
            return View(addresses);
        }
    }
}
