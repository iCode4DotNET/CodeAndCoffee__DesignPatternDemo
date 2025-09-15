namespace Strategies.Converter
{
    public class GenericCurrencyConverter : ICurrencyStrategy
    {
        public string CurrencyCode { get; }
        private decimal _exchangeRate;

        public GenericCurrencyConverter(string currencyCode, decimal exchangeRate)
        {
            CurrencyCode = currencyCode;
            _exchangeRate = exchangeRate;
        }

        public virtual decimal Convert(decimal amount) => amount * _exchangeRate;
        public void UpdateExchangeRate(decimal newRate) => _exchangeRate = newRate;
    }
}