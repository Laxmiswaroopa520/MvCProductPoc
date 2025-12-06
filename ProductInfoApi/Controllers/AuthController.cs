using Microsoft.AspNetCore.Authentication;
//using Microsoft.AspNetCore.Authentication.Cookies; no need to include this package after 5
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel;
using System.Security.Claims;

public class AuthController : Controller
{
    [HttpGet]
    public IActionResult Login()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Login(string username, string password)
    {
        // Dummy authentication (replace with DB check)
        if (username == "admin" && password == "123")
        {
            var claims = new List<Claim>            //A Claim is a piece of information about the user.
            {
                new Claim(ClaimTypes.Name, username),       //username=admin
                new Claim("Department", "IT"),
                //new Claim("Role", "Admin")
                new Claim(ClaimTypes.Role, "Admin")     // role=admin (important for authorization)

            };

           // These claims go inside the login cookie.When user logs in, their claims get stored in the cookie.
            //So next time user visits site → cookie gets read → user stays logged in.

            var identity = new ClaimsIdentity(claims, "MyCookieAuth"); // Claims Identity:: A container that holds all claims for a user + the authentication method used.
            var userPrincipal = new ClaimsPrincipal(identity);             //This is the main object that represents the logged-in user.

            await HttpContext.SignInAsync("MyCookieAuth", userPrincipal);

            return RedirectToAction("Index", "Product");        //After successful login, user is moved to Product home page.
        }

        ViewBag.Error = "Invalid credentials!";
        return View();
    }

    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync("MyCookieAuth");     // removes the authentication cookie.
        return RedirectToAction("Login");                   // redirects to login page
    }

    public IActionResult Denied()           //User logged in but doesn't have the required role.
    {
        return View();
    }
}


// This authentication is used inside the product controller for authenticating purpose. means we are making use of our auth controller inside the product controller..
//Claims → Data ;ClaimsIdentity → User record;ClaimsPrincipal → Logged-in user

/* What happens here?

ASP.NET Core:

Encrypts all user claims.

Stores them in a cookie.

Sends cookie to the browser.

This is your login session.

That cookie is then sent with every request automatically.

ASP.NET Core decodes the cookie → rebuilds ClaimsPrincipal → your user stays logged in.

-> This is why you don’t need to log in again on every request

Cookies store your authentication state.
*/


// created database for storing product details not for login purpose..