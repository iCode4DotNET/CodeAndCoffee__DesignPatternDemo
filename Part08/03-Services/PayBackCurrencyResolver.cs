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

        /// <summary>
        /// Based of Amount and Currency , Select the PayBack Currency
        /// </summary>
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

            return result ??  throw new InvalidOperationException("No suitable currency available for payback.");

            #region [ Simple Version ]
            /*
            string result = null;
            List<string> availableCurrencies = _cashReserveManager.GetAvailableCurrencies();
            List<string> eligibleCurrencies = new List<string>();

            foreach (string currency in availableCurrencies)
            {
                var converter = _converterFactory.GetConverter(currency);
                var convertedAmount = converter.Convert(paybackAmount);

                if (_cashReserveManager.HasEnoughCash(currency, convertedAmount))
                {
                    eligibleCurrencies.Add(currency);
                }
            }

            string lowestRateCurrency = null;
            decimal lowestRate = decimal.MaxValue;

            foreach (string currency in eligibleCurrencies)
            {
                var converter = _converterFactory.GetConverter(currency);
                decimal rate = converter.Convert(1);

                if (rate < lowestRate)
                {
                    lowestRate = rate;
                    lowestRateCurrency = currency;
                }
            }

            result = lowestRateCurrency; 
            */
            #endregion

        }
    }
}