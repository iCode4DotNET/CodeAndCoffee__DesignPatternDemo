using Factory;
using Strategies.PayBack;

namespace Services
{
    public class PaybackStrategySelector
    {
        private readonly PayBackCurrencyResolver _payBackCurrency;
        private readonly CurrencyConverterFactory _converterFactory;

        public PaybackStrategySelector(PayBackCurrencyResolver resolver, CurrencyConverterFactory converterFactory)
        {
            _payBackCurrency = resolver;
            _converterFactory = converterFactory;
        }

        public ICashPayBackStrategy SelectStrategy(decimal paidAmount, decimal totalPrice, string paidCurrency, out string resolvedCurrency)
        {
            decimal paybackAmount = paidAmount - totalPrice;
            resolvedCurrency = _payBackCurrency.Resolve(paybackAmount, paidCurrency);

            return resolvedCurrency == paidCurrency
                ? new SameCurrencyPayback()
                : new MultiCurrencyPayback(_converterFactory.GetConverter(resolvedCurrency));
        }
    }
}