using LoginFormMvcBindingDemo.Models;
using Microsoft.AspNetCore.Mvc;

namespace LoginFormMvcBindingDemo.Controllers
{
    public class AccountController : Controller
    {
        
        //  Login FORM submission (FromForm)            // from form default model binding reads form files for LoginFormModel
        [HttpPost]
        public IActionResult Login([FromForm] LoginFormModel model)
        {
            if (!ModelState.IsValid)
                return View(model);         //model is a loginform model for reading data like username,password.

            return Content($"FORM LOGIN SUCCESS: {model.Username}");
        }


        
        // Login API (FromBody → JSON)      // from body tells model binder to read JSON from body and deserialize to loginAPIModel.
        [HttpPost("api/login")]
        public IActionResult ApiLogin([FromBody] LoginApiModel model)
        {
            if (model.Username == "admin" && model.Password == "123456")
                return Ok(new { message = "API Login Success" });

            return Unauthorized(new { error = "Invalid credentials" });
        }


        //  Route Binding - /account/profile/10   ::Get method                      //https://localhost:7216/account/profile/5
        [HttpGet("account/profile/{id}")]
        public IActionResult Profile([FromRoute] int id)
        {
            return Content($"Profile Page of user id {id}");
        }

        //  Show Login page  get method
        public IActionResult Login()
        {
            return View(new LoginFormModel());              //dont' simply return view() becuase inside view it will trying to print username which is not avaialabe
       // it returns new instance so that @model in the view is never null. this avoid null reference excpetion when it is trying to access @model.Username.
        }

    }
}
