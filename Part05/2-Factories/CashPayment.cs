using Strategies;

namespace Factories
{
    public class CashPayment : IPayment
    {
        public void ProcessPayment(decimal amount, ICurrencyStrategy strategy)
        {
            decimal convertedAmount = strategy.Convert(amount);
            Console.WriteLine($"Processing cash payment of {convertedAmount} using {strategy.GetType().Name}.");
        }
    }

}
