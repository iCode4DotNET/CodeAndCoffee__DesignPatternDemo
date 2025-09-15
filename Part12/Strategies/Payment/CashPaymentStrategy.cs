namespace Strategies.Payment
{
    public class CashPaymentStrategy : IPaymentStrategy
    {
        public void ProcessPayment(decimal paidAmount, decimal basePrice, string currency)
        {
            decimal payback = paidAmount - basePrice;

            if (payback < 0)
                throw new Exception("Insufficient cash.");

            Console.WriteLine($"Cash accepted. Payback: {payback} {currency}");
        }
    }
}