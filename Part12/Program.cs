using Services;
using Strategies.Payment;

namespace Part12
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");

            IPaymentStrategy strategy = new CashPaymentStrategy();
            PaymentContext payment = new PaymentContext(strategy, basePrice: 100, paidAmount: 120, currency: "USD");
            payment.Process();

            Console.WriteLine("---------------");

            //payment = new PaymentContext(strategy, basePrice: 100, paidAmount: 50, currency: "USD");
           // payment.Process();
        }
    }
}