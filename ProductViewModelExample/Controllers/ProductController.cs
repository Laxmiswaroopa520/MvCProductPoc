using Microsoft.AspNetCore.Mvc;

namespace ProductViewModelExample.Controllers
{
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.AspNetCore.Mvc.Rendering;               //Provides SelectListItem, used for dropdown lists.
    using Microsoft.EntityFrameworkCore;
    using ProductViewModelExample.Data;
 
    using ProductViewModelExample.Models;
    using ProductViewModelExample.ViewModels;
    

    public class ProductController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _env;

        public ProductController(ApplicationDbContext context, IWebHostEnvironment env)     //gives WebRootPath (path to wwwroot) so you can store files.
        {
            _context = context;
            _env = env;
        }
        public IActionResult Index()
        {
            var products = _context.Products
                .Include(p => p.Category)
                .ToList();                      //Runs query; Gets all data;Converts each row to Product objects ;Fills Product.Category automatically

            return View(products);          //This sends the data to the Index.cshtml view.
        }

        // GET: Show Create page
        public IActionResult Create()
        {
            var vm = new ProductCreateViewModel
            {
                Categories = _context.Categories
                    .Select(c => new SelectListItem
                    {
                        Value = c.Id.ToString(),
                        Text = c.Name
                    }).ToList()
            };

            return View(vm);
        }

        // POST: Handle form submission
        [HttpPost]
        public IActionResult Create(ProductCreateViewModel vm)
        {
            if (!ModelState.IsValid)
            {
                return View(vm);
            }

            if (vm.Price != vm.ConfirmPrice)
            {
                ModelState.AddModelError("", "Price and Confirm Price must match");
                return View(vm);
            }

            // SAVE IMAGE
            string fileName = null;
            if (vm.ImageFile != null)
            {
                fileName = Guid.NewGuid() + Path.GetExtension(vm.ImageFile.FileName);
                string path = Path.Combine(_env.WebRootPath, "product-images", fileName);

                using (var stream = new FileStream(path, FileMode.Create))
                {
                    vm.ImageFile.CopyTo(stream);
                }
            }

            // MAP ViewModel → Model
            var product = new Product
            {
                Name = vm.Name,
                Price = vm.Price,
                CategoryId = vm.CategoryId,
                ImagePath = fileName
            };

            _context.Products.Add(product);
            _context.SaveChanges();

            return RedirectToAction("Index");
        }
    }

}
