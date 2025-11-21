using Microsoft.AspNetCore.Mvc;

namespace IntroExampleMVC.Controllers
{
    public class StudentController : Controller
    {
        public IActionResult Index()
        {
            ViewData["Message"] = "Student Details Page";
            return View();
        }
    }
}
