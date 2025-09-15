using Strategies.Converter;

namespace Factory
{
    public class CurrencyConverterFactory
    {
        private readonly Dictionary<string, decimal> _exchangeRates;

        public CurrencyConverterFactory(Dictionary<string, decimal> exchangeRates)
        {
            _exchangeRates = exchangeRates;
        }

        public ICurrencyStrategy GetConverter(string currencyCode)
        {
            if (!_exchangeRates.ContainsKey(currencyCode))
                throw new ArgumentException($"Exchange rate not found for currency: {currencyCode}");

            return new GenericCurrencyConverter(currencyCode, _exchangeRates[currencyCode]);
        }
    }

}
