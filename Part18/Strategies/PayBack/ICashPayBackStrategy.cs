namespace Strategies.PayBack
{
    public interface ICashPayBackStrategy
    {
        (decimal amount, string currency) CalculatePayback(decimal paidAmount, decimal totalPrice, string paidCurrency, string? preferredCurrency);
    }
}