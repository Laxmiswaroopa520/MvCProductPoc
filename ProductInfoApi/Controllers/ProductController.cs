using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using ProductInfoApi.Data;
using ProductInfoApi.Models;
using System.Diagnostics;

namespace ProductInfoApi.Controllers
{
    [Authorize]      // Entire controller requires login
    public class ProductController : Controller
    {
        private readonly ILogger<ProductController> _logger;        // ILogger logs errors/Info for custom middlewares..
        private readonly ProductDbContext _context;

        // Inject BOTH Logger + DbContext
        public ProductController(ILogger<ProductController> logger,
                                 ProductDbContext context)
        {
            _logger = logger;
            _context = context;
        }

        //  LIST PRODUCTS 
        public IActionResult Index()
        {
            var products = _context.Products.ToList();   // Fetch all products from SQL Server
            return View(products);                       // Pass it to Index.cshtml
        }
        public IActionResult Privacy()              //Accessible to any authenticated user
        {
            return View();
        }

        // ---- CREATE PRODUCT (GET) ---
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        // ----- CREATE PRODUCT (POST) ----
        [HttpPost]
        public IActionResult Create(Product product)
        {
            if (ModelState.IsValid)
            {
                _context.Products.Add(product);
                _context.SaveChanges();     // Insert into SQL DB
                return RedirectToAction("Index");       //  Redirects back to product list
            }

            return View(product);
        }

        // --- DETAILS PAGE ---
        public IActionResult Details(int id)                    // GET: /Product/Details/1  your pages        // authentication:   Accessible to any authenticated user
        {
            var product = _context.Products.FirstOrDefault(p => p.Id == id);                    //Creates an object containing product info. Passes data to Details.cshtml using View(model).

            if (product == null)
                return NotFound();

            return View(product);
        }

        // ONLY Admin role can access this action
        [Authorize(Roles = "Admin")]
        public IActionResult AdminOnlyPage()
        {
            return View();
        }

         // Anyone logged in can see error page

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
