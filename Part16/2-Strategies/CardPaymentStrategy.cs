using Shared;

namespace Strategies
{
    public class CardPaymentStrategy : IPaymentStrategy
    {
        private decimal ApplyFeeAmount(decimal basePrice)
        {
            return basePrice * 1.015m;
        }

        public void ProcessPayment(PaymentContext context)
        {
            decimal totalPrice = ApplyFeeAmount(context.BasePrice);

            string transactionId = Guid.NewGuid().ToString();

            Console.WriteLine($"Preauthorization hold placed for {totalPrice} {context.Currency} [TXN: {transactionId}]");

            Console.WriteLine($"Card Payment Captured: {totalPrice} {context.Currency} [TXN: {transactionId}]");
        }
    }
}