using Strategies;

namespace Observer
{
    public class CurrencyStrategyObserver : ICurrencyStrategy
    {
        private decimal _exchangeRate = 1.0m;
        public decimal Convert(decimal amount) => amount * _exchangeRate;

        public void UpdateExchangeRate(decimal newRate)
        {
            _exchangeRate = newRate;
            Console.WriteLine($"Exchange rate updated: {_exchangeRate}");
        }
    }
}