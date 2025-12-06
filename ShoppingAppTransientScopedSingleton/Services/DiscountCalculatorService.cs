//fresh instance each time:: transient
using ShoppingAppTransientScopedSingleton.Interfaces;
namespace ShoppingAppTransientScopedSingleton.Services
{
    public class DiscountCalculatorService:IDiscountCalculator
    {
    //    private readonly string _id = Guid.NewGuid().ToString();            // unique id :previdous example just need to know that's it..
        public decimal ApplyDiscount(decimal amount)        
        {
            return amount * 0.90m;  //10% discount
        }


    }
}
