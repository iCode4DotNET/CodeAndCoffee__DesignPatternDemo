namespace Part08_Temp
{
    public interface ICashPayBackStrategy
    {
        (decimal amount, string currency) CalculatePayback(decimal paidAmount, decimal totalPrice, string paidCurrency, string preferredCurrency);
    }


    public class SameCurrencyPayback : ICashPayBackStrategy
    {
        public (decimal amount, string currency) CalculatePayback(decimal paidAmount, decimal totalPrice, string paidCurrency, string preferredCurrency)
        {
            return (paidAmount - totalPrice, paidCurrency);
        }
    }

    public class MultiCurrencyPayback : ICashPayBackStrategy
    {
        private readonly ICurrencyStrategy _converter;

        public MultiCurrencyPayback(ICurrencyStrategy converter)
        {
            _converter = converter;
        }

        public (decimal amount, string currency) CalculatePayback(decimal paidAmount, decimal totalPrice, string paidCurrency, string preferredCurrency)
        {
            decimal rawPayback = paidAmount - totalPrice;
            decimal converted = _converter.Convert(rawPayback);
            return (converted, preferredCurrency);
        }
    }

}
