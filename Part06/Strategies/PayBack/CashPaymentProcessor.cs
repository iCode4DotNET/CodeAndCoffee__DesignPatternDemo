namespace Strategies.PayBack
{
    public class CashPaymentProcessor
    {
        private readonly ICashPayBackStrategy _paymentStrategy;

        public CashPaymentProcessor(ICashPayBackStrategy paymentStrategy)
        {
            _paymentStrategy = paymentStrategy;
        }

        public void ProcessPayment(decimal paidAmount, decimal totalPrice, string paidCurrency, string? preferredCurrency)
        {
            var (paybackAmount, currency) = _paymentStrategy.CalculatePayback(paidAmount, totalPrice, paidCurrency, preferredCurrency);
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"You paid {paidAmount} in {paidCurrency} , The Payback Amount is: {paybackAmount} in {currency} !");
        }
    }
}