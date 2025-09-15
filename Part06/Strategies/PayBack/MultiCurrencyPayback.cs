using Strategies.Converter;

namespace Strategies.PayBack
{
    public class MultiCurrencyPayback : ICashPayBackStrategy
    {
        private readonly ICurrencyStrategy _currencyStrategy;

        public MultiCurrencyPayback(ICurrencyStrategy currencyStrategy)
        {
            _currencyStrategy = currencyStrategy;
        }

        public (decimal amount, string currency) CalculatePayback(decimal paidAmount,
                                                                  decimal totalPrice,
                                                                  string paidCurrency,
                                                                  string? preferredCurrency)
        {
            decimal paybackAmount = paidAmount - totalPrice;

            decimal convertedAmount = _currencyStrategy.Convert(paybackAmount);
            return (convertedAmount, preferredCurrency ?? "");
        }
    }
}