using Microsoft.AspNetCore.Mvc.Rendering;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;


namespace ProductViewModelExample.ViewModels   // <-- replace with your actual namespace
{
    public class ProductCreateViewModel
    {
        public string Name { get; set; } = string.Empty;

        public decimal Price { get; set; }
        [Compare("Price", ErrorMessage = "Price and Confirm Price must match")]
        public decimal ConfirmPrice { get; set; }

        public int CategoryId { get; set; }

        public List<SelectListItem> Categories { get; set; } = new();

        public IFormFile? ImageFile { get; set; }
    }
}
