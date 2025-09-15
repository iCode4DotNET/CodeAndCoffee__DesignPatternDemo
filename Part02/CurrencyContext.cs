using Strategies;

namespace Part02
{
    public class CurrencyContext
    {
        private ICurrencyStrategy _strategy;

        public CurrencyContext(ICurrencyStrategy strategy)
        {
            _strategy = strategy;
        }

        public decimal ConvertAmount(decimal amount)
        {
            var result = _strategy.Convert(amount);
            Console.WriteLine($"Convert {amount}$ using {_strategy.GetType().Name} = {result}");
            return result;
        }
    }
}