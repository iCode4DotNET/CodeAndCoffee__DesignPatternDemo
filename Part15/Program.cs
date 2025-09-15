using Decorators;
using Strategies.Payment;

namespace Part15
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");

            IPaymentStrategy cardStrategy = new CardPaymentStrategy();

            IPaymentStrategy decoratedStrategy = new ReceiptPaymentDecorator(new SecurePaymentDecorator(new FeePaymentDecorator(cardStrategy)));

            var fee = new FeePaymentDecorator(cardStrategy);
            var secure = new SecurePaymentDecorator(fee);
            var receipt = new ReceiptPaymentDecorator(secure);

            receipt.ProcessPayment(100, 100, "USD");
        }
    }
}
