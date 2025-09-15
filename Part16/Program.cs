using Decorators;
using Shared;
using Strategies;

namespace Part16
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");

            IPaymentStrategy cardStrategy = new CardPaymentStrategy();

            IPaymentStrategy decoratedStrategy = new ReceiptPaymentDecorator(
                new SecurePaymentDecorator(
                    new FeePaymentDecorator(cardStrategy)
                )
            );

          

            var fee = new FeePaymentDecorator(cardStrategy);
            var secure = new SecurePaymentDecorator(fee);
            var receipt = new ReceiptPaymentDecorator(secure);

            receipt.ProcessPayment(new PaymentContext(100,100,"USD"));
        }
    }
}