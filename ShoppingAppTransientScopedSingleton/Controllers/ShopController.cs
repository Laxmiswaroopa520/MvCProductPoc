using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ShoppingAppTransientScopedSingleton.Data;
using ShoppingAppTransientScopedSingleton.Interfaces;

namespace ShoppingAppTransientScopedSingleton.Controllers
{
    public class ShopController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IDiscountCalculator _discount;
        private readonly IShoppingCart _cart;
        private readonly IAppSettingsCache _cache;

        public ShopController(AppDbContext context, IDiscountCalculator discount, IShoppingCart cart,
                                    IAppSettingsCache cache)
        {
            _context = context;
            _discount = discount;
            _cart = cart;
            _cache = cache;
        }

        public async Task<IActionResult> Index()
        {
            // Get products from db
            var products = await _context.Products.ToListAsync();

            // Add first product to cart (demo)
            _cart.AddItem(products.First());

            var cartTotal = _cart.GetCartTotal();

            // Apply discount (Transient used here)
            var discountedTotal = _discount.ApplyDiscount(cartTotal);

            // Cached categories (Singleton)
            var categories = _cache.GetCachedCategories();

            var model = new
            {
                Products = products,
                CartTotal = cartTotal,
                DiscountedTotal = discountedTotal,
                CachedCategories = categories.Select(c => c.Name)
            };

            return View(model);
        }
    }
}