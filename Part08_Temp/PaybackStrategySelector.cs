namespace Part08_Temp
{
    public class PaybackStrategySelector
    {
        private readonly PayBackCurrencyResolver _currencyResolver;

        public PaybackStrategySelector(PayBackCurrencyResolver currencyResolver)
        {
            _currencyResolver = currencyResolver;
        }

        public ICashPayBackStrategy SelectStrategy(decimal paidAmount, decimal totalPrice, string paidCurrency, out string resolvedCurrency)
        {
            decimal paybackAmount = paidAmount - totalPrice;
            resolvedCurrency = _currencyResolver.Resolve(paybackAmount, paidCurrency);

            if (resolvedCurrency == paidCurrency)
                return new SameCurrencyPayback();

            ICurrencyStrategy converter = GetCurrencyConverter(resolvedCurrency);
            return new MultiCurrencyPayback(converter);
        }

        private ICurrencyStrategy GetCurrencyConverter(string currency)
        {
            return currency switch
            {
                "USD" => new USDConverter(),
                "AED" => new DirhamConverter(),
                "EUR" => new EURConverter(),
                _ => throw new ArgumentException($"Unsupported currency: {currency}")
            };
        }
    }


}
