using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using ProductInfoApi.Models;
using System.Diagnostics;

namespace ProductInfoApi.Controllers
{
    public class ProductController : Controller
    {
        private readonly ILogger<ProductController> _logger;

        public ProductController(ILogger<ProductController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            return View();   
        }

        public IActionResult Privacy()
        {
            return View();  
        }

        // GET: /Product/Details/1  your pages
        public IActionResult Details(int id)
        {
            var product = new
            {
                Id = id,
                Name = "Laptop",
                Price = 45000
            };

            return View(product);
        }





        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel
            {
                RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier
            });
        }
    }
}
