using Microsoft.AspNetCore.Mvc;

namespace AdminLayoutViewStartViewImportExample.Controllers
{
    public class AdminController : Controller
    {
        public IActionResult Dashboard() => View();
        public IActionResult Users() => View();
    }
}
