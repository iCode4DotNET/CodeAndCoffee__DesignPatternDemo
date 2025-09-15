namespace Strategies.Converter
{
    public class DirhamConverter : ICurrencyStrategy
    {
        private decimal _exchangeRate = 3.67m;
        public decimal Convert(decimal amount) => amount * _exchangeRate;

        public void UpdateExchangeRate(decimal newRate)
        {
            _exchangeRate = newRate;
        }
    }
}