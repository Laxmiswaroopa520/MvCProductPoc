using Microsoft.AspNetCore.Mvc;
// web api code returns json data
namespace ProductInfoApi.Controllers
{

    using Microsoft.AspNetCore.Mvc;

    [ApiController]
    [Route("api/[controller]")]             //Defines the Base URL for the controller.[controller] means: take the class name without "Controller"/api/productapi

    public class ProductApiController : ControllerBase      //ControllerBase is used for APIs (JSON return) :does not support views
    {
        [HttpGet("info")]
        public IActionResult GetInfo()
        {
            return Ok(new { Id = 1, Name = "Laptop", Price = 45000 });
            
        }

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            return Ok(new { ProductId = id, Message = "Fetched successfully" });
        }
    }
}
