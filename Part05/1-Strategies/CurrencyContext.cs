using Strategies;

namespace Part05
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
            return _strategy.Convert(amount);
        }
    }
}