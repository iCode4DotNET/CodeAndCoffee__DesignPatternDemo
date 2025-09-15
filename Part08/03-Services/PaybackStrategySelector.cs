using Factory;
using Strategies.PayBack;

namespace Services
{
    public class PaybackStrategySelector
    {
        private readonly PayBackCurrencyResolver _payBackResolver;
        private readonly CurrencyConverterFactory _converterFactory;

        public PaybackStrategySelector(PayBackCurrencyResolver resolver, CurrencyConverterFactory converterFactory)
        {
            _payBackResolver = resolver;
            _converterFactory = converterFactory;
        }

        public ICashPayBackStrategy SelectStrategy(decimal paidAmount, decimal totalPrice, string paidCurrency, out string resolvedCurrency)
        {
            decimal paybackAmount = paidAmount - totalPrice;
            resolvedCurrency = _payBackResolver.Resolve(paybackAmount, paidCurrency);

            return resolvedCurrency == paidCurrency
                ? new SameCurrencyPayback()
                : new MultiCurrencyPayback(_converterFactory.GetConverter(resolvedCurrency));
        }
    }
}