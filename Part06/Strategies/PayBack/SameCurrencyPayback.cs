namespace Strategies.PayBack
{
    public class SameCurrencyPayback : ICashPayBackStrategy
    {
        public (decimal amount, string currency) CalculatePayback(decimal paidAmount, 
                                                                  decimal totalPrice, 
                                                                  string paidCurrency, 
                                                                  string? preferredCurrency)
        {

            // here preferredCurrency is useless

            decimal paybackAmount = paidAmount - totalPrice;
            return (paybackAmount, paidCurrency);
        }
    }
}