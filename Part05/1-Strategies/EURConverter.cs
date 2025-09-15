namespace Strategies
{
    public class EURConverter : ICurrencyStrategy
    {
        private decimal _exchangeRate = 0.85m;
        public decimal Convert(decimal amount) => amount * _exchangeRate;

        public void UpdateExchangeRate(decimal newRate)
        {
            _exchangeRate *= newRate;
            // Here we are directly assign the new rate,
            // but in your scenario, you could multiply or divide or subtract them
        }
    }
}