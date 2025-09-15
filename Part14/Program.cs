using Observers;

namespace Part14
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");

            PaymentNotifier paymentNotifier = new ();
            paymentNotifier.Attach(new EmailNotifier());
            paymentNotifier.Attach(new SmsNotifier());
            paymentNotifier.Attach(new AdminLogNotifier());

            paymentNotifier.NotifyObservers("Payment of $100 completed!");

        }
    }
}