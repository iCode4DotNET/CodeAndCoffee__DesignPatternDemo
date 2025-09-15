using Factory;

namespace Services
{
    public class PayBackCurrencyResolver
    {
        private readonly CashReserveManager _cashReserveManager;
        private readonly CurrencyConverterFactory _converterFactory;

        public PayBackCurrencyResolver(CashReserveManager cashReserveManager, CurrencyConverterFactory converterFactory)
        {
            _cashReserveManager = cashReserveManager;
            _converterFactory = converterFactory;
        }

        public string Resolve(decimal paybackAmount, string paidCurrency)
        {
            if (_cashReserveManager.HasEnoughCash(paidCurrency, paybackAmount))
                return paidCurrency;

            var result = _cashReserveManager.GetAvailableCurrencies()
                .Where(currency =>
                {
                    var converter = _converterFactory.GetConverter(currency);
                    var convertedAmount = converter.Convert(paybackAmount);
                    return _cashReserveManager.HasEnoughCash(currency, convertedAmount);
                })
                .OrderBy(currency => _converterFactory.GetConverter(currency).Convert(1)) // lowest rate
                .FirstOrDefault();

            return result ?? throw new InvalidOperationException("No suitable currency available for payback.");
        }
    }
}