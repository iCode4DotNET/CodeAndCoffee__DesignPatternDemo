using Strategies;

namespace Factories
{
    public class CreditCardPayment : IPayment
    {
        public void ProcessPayment(decimal amount, ICurrencyStrategy strategy)
        {
            decimal convertedAmount = strategy.Convert(amount);
            Console.WriteLine($"Processing credit card payment of {convertedAmount} using {strategy.GetType().Name}.");
        }
    }
}