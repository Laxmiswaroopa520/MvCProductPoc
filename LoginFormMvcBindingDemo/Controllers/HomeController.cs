using LoginFormMvcBindingDemo.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace LoginFormMvcBindingDemo.Controllers
{
    public class HomeController : Controller
    {
        // Example: https://localhost:7216/?refSource=google&utm=ad1
        //FromQuery
        public IActionResult Index([FromQuery] string refSource, [FromQuery] string utm)
        {
            // Save reference into cookie
            if (!string.IsNullOrEmpty(refSource))
                Response.Cookies.Append("refSource", refSource);    //Saves refSource inside a browser cookie

            ViewBag.Ref = refSource;
            ViewBag.Utm = utm;

            return View();      // Sends values to view
        }


        // Read Headers + Cookies    //request reads a request header(user-agent) :: it is your browser's identity string:like mozilla/5.0
        [HttpGet("tracking")]
        public IActionResult Track([FromHeader(Name = "User-Agent")] string userAgent)
        {
            string cookieValue = Request.Cookies["refSource"];          //reads the cookie stored earilier        // you shouldn't use FromCookie

            return Content(
                $"User-Agent: {userAgent}\nRefCookie: {cookieValue}"                //https://localhost:7216/?refSource=google&utm=ad1..now cookie value will be google 

            );
        }
    }
}
