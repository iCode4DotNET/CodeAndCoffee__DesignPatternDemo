using Strategies.Payment;

namespace Decorators
{
    public class ReceiptPaymentDecorator : PaymentDecorator
    {
        public ReceiptPaymentDecorator(IPaymentStrategy innerStrategy) : base(innerStrategy) { }

        public override void ProcessPayment(decimal paidAmount, decimal basePrice, string currency)
        {
            Console.WriteLine("--------Enter Receipt Payment-------------");

            base.ProcessPayment(paidAmount, basePrice, currency);
            PrintReceipt(paidAmount, basePrice, currency);
        }

        private void PrintReceipt(decimal paidAmount, decimal basePrice, string currency)
        {
            Console.WriteLine($"Receipt: Paid {paidAmount} {currency} for item priced at {basePrice} {currency}");
        }
    }
}