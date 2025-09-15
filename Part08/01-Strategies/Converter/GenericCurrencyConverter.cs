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


    public class GBPConverter : GenericCurrencyConverter
    {
        public GBPConverter(string currencyCode, decimal rate) : base(currencyCode, rate) { }

        public override decimal Convert(decimal amount)
        {
            decimal raw = base.Convert(amount);
            return Math.Round(raw * 20, MidpointRounding.AwayFromZero) / 20; // Round to nearest 0.05
        }
    }

}