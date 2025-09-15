namespace Strategies.Payment
{
    public class CardPaymentStrategy : IPaymentStrategy
    {
        private decimal ApplyFeeAmount(decimal basePrice)
        {
            return basePrice * 1.015m;
        }

        public void ProcessPayment(decimal paidAmount, decimal basePrice, string currency)
        {

            decimal totalPrice = ApplyFeeAmount(basePrice);

            string transactionId = Guid.NewGuid().ToString();

            Console.WriteLine($"Preauthorization hold placed for {totalPrice} {currency} [TXN: {transactionId}]");

            Console.WriteLine($"Card Payment Captured: {totalPrice} {currency} [TXN: {transactionId}]");
        }
    }
}