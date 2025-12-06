//Scoped service:: lives only during one HTTP Request
// Stores cart items within the controller flow
// Disposed after response is sent.

using ShoppingAppTransientScopedSingleton.Interfaces;
using ShoppingAppTransientScopedSingleton.Models;
namespace ShoppingAppTransientScopedSingleton.Services
{
    public class ShoppingCartService:IShoppingCart
    {
       // private readonly string _id = Guid.NewGuid().ToString();
         private readonly List<Product> _items=new List<Product>();
        public void AddItem(Product product)
        {
            _items.Add(product);
        }

        public decimal GetCartTotal()
        {
            return _items.Sum(p => p.Price);
        }

    }
}
