using Factories;

namespace Part03
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");

            IPayment payment = PaymentFactory.CreatePayment("CreditCard");
            payment.ProcessPayment(200);

            payment = PaymentFactory.CreatePayment("Cash");
            payment.ProcessPayment(300);
        }
    }
}