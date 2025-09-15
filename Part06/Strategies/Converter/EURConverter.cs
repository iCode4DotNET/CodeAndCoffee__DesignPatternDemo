namespace Strategies.Converter
{
    public class EURConverter : ICurrencyStrategy
    {
        private decimal _exchangeRate = 0.85m;
        public decimal Convert(decimal amount) => amount * _exchangeRate;

        public void UpdateExchangeRate(decimal newRate)
        {
            _exchangeRate = newRate;
        }
    }
}