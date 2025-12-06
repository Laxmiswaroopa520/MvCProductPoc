using Microsoft.AspNetCore.Mvc;
using UserPortalValidationsExample.Models;
namespace UserPortalValidationsExample.Controllers
{
    /*  public class ContactController : Controller
      {
          [HttpPost]
          public IActionResult Send(ContactModel model)
          {
              if (!ModelState.IsValid)
                  return View("~/Views/Home/Contact.cshtml", model);

              ViewBag.Message = "Message sent!";
              return View("~/Views/Home/Contact.cshtml");
          }
      }
  }

  */
    public class ContactController : Controller
    {
        public IActionResult Contact()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Contact(ContactModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            ViewBag.Message = "Your message has been sent!";
            return View();
        }
    }
}