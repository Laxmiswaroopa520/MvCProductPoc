using Microsoft.AspNetCore.Mvc;

namespace ProductInfoApi.Controllers
{

    using Microsoft.AspNetCore.Mvc;

    [ApiController]
    [Route("api/[controller]")]
    public class ProductApiController : ControllerBase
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
