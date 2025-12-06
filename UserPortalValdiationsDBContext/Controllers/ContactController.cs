using Microsoft.AspNetCore.Mvc;
using UserPortalValdiationsDBContext.Interfaces;
using UserPortalValdiationsDBContext.Models;

namespace UserPortalValdiationsDBContext.Controllers
{
    public class ContactController : Controller
    {
        private readonly IContactService _contactService;

        public ContactController(IContactService contactService)
        {
            _contactService = contactService;
        }

        public IActionResult Index()
        {
            ViewBag.Contacts = _contactService.GetAllContacts();
            return View();
        }

        [HttpPost]
        public IActionResult Index(ContactModel model)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Contacts = _contactService.GetAllContacts();
                return View(model);
            }

            _contactService.AddContact(model);
            ViewBag.Message = "Message sent!";
            ViewBag.Contacts = _contactService.GetAllContacts();
            return View();
        }
    }
}
