using Microsoft.AspNetCore.Mvc;

namespace IntroExampleMVC.Controllers
{
    public class StudentController : Controller
    {
        public IActionResult Info()
        {
            ViewData["Message"] = "Student Details Page";
            return View();
        }
    }
}
