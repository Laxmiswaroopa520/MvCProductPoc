//singleton services: same through entire application
// Loads at startup ;; never hits database again
// Best for categories,settings,config data

using Microsoft.EntityFrameworkCore;
using ShoppingAppTransientScopedSingleton.Data;
using ShoppingAppTransientScopedSingleton.Interfaces;
using ShoppingAppTransientScopedSingleton.Models;

namespace ShoppingAppTransientScopedSingleton.Services
{
    public class AppSettingsCacheService:IAppSettingsCache
    {
        //  private readonly string _id = Guid.NewGuid().ToString();        //A GUID is a globally unique ID like:2c4a81ff-0aba-4be5-a93c-04f33351f1e9
        private readonly IReadOnlyList<Category> _categories;           //This is an interface method.The method will return a read-only list of Category objects.You can only read the objects

                                                                          //why readonly::Because this is used in a Singleton cache, and we don't want anyone accidentally modifying cached data.
     /*   public AppSettingsCacheService(AppDbContext context)
        {                                                                 // It wont work becuase you are using scoped service inside singleton which is not possible
            //Load at start up ->It will persist forever
            _categories = context.Categories.ToList();
        }
     */

        public AppSettingsCacheService(IDbContextFactory<AppDbContext> factory)
        {                                               // instead use IDBcontext facotory::Factory creates fresh DbContext on demand
            // Create safe DbContext instance for singleton
            using var context = factory.CreateDbContext();

            // Load ONCE at startup → never hits DB again
            _categories = context.Categories.ToList();
        }

        public IReadOnlyList<Category> GetCachedCategories()
        {
            return _categories;
        }
    }
}


/* How Your Singleton Works Now
It loads categories only once at application startup
It does NOT hit the database again
It returns the same list every time
It avoids lifetime mismatch
It behaves exactly like a real cache
*/