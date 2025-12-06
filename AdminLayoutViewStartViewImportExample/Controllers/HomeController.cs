using AdminLayoutViewStartViewImportExample.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace AdminLayoutViewStartViewImportExample.Controllers
{
    using Microsoft.AspNetCore.Mvc;
       public class HomeController : Controller
        {
            public IActionResult Index() => View();
            public IActionResult About() => View();
        }
} 


