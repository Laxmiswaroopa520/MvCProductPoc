// Scoped interface: because cart should be same for each user request
using ShoppingAppTransientScopedSingleton.Models;

namespace ShoppingAppTransientScopedSingleton.Interfaces
{
    public interface IShoppingCart
    {
        void AddItem(Product product);
        decimal GetCartTotal();

    }
}
