//Singleton interface: like appsettings/layout should be same through out the application
namespace ShoppingAppTransientScopedSingleton.Interfaces
{
    using ShoppingAppTransientScopedSingleton.Models;
    public interface IAppSettingsCache
    {
        IReadOnlyList<Category> GetCachedCategories();
    }
}
