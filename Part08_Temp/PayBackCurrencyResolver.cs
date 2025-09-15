namespace Part08_Temp
{
    public class PayBackCurrencyResolver
    {
        private readonly CashReserveManager _cashReserveManager;

        public PayBackCurrencyResolver(CashReserveManager cashReserveManager)
        {
            _cashReserveManager = cashReserveManager;
        }

        public string Resolve(decimal paybackAmount, string paidCurrency)
        {
            if (_cashReserveManager.HasEnoughCash(paidCurrency, paybackAmount))
                return paidCurrency;

            // Try fallback currencies
            foreach (var currency in _cashReserveManager.GetAvailableCurrencies())
            {
                if (currency == paidCurrency) continue;

                ICurrencyStrategy converter = currency switch
                {
                    "USD" => new USDConverter(),
                    "AED" => new DirhamConverter(),
                    "EUR" => new EURConverter(),
                };


                if (converter == null) continue;

                var converted = converter.Convert(paybackAmount);
                if (_cashReserveManager.HasEnoughCash(currency, converted))
                    return currency;
            }

            return paidCurrency; // fallback to original if nothing else works
        }
    }

}
