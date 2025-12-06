//Transient interface because everytime it needs to calcuate new discount

namespace ShoppingAppTransientScopedSingleton.Interfaces
{
    public interface IDiscountCalculator
    {
        decimal ApplyDiscount(decimal amount);
    }
}
