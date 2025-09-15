using Services;
using Shared;

namespace Strategies.Payment
{
    public class CardPaymentStrategy : IPaymentStrategy
    {
        private readonly Logger _logger;

        public CardPaymentStrategy(Logger logger)
        {
            _logger = logger;
        }

        private decimal ApplyFeeAmount(decimal basePrice)
        {
            return basePrice * 1.015m;
        }

        public void ProcessPayment(decimal paidAmount, decimal basePrice, string currency)
        {
            Console.WriteLine($"You Paid {paidAmount} for a Product with Price {basePrice} in {currency} Via Card !");

            decimal totalPrice = ApplyFeeAmount(basePrice);

            string transactionId = Guid.NewGuid().ToString();

            Console.WriteLine($"Preauthorization hold placed for {totalPrice} {currency} [TXN: {transactionId}]");

            // Simulate final capture
            Console.WriteLine($"Card Payment Captured: {totalPrice} {currency} [TXN: {transactionId}]");
            _logger.LogTransaction("CardPayment", currency, totalPrice);
        }

        public void ProcessPayment(PaymentContext context)
        {
            Console.WriteLine($"💳 Card charged: {context.FinalPrice} {context.Currency}");
            _logger.LogTransaction("CardPayment", context.Currency, context.FinalPrice);
        }
    }
}