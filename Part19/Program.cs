using Builder;
using Facade;

namespace Part19
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");

             var paymentSystem = new PaymentSystemFacade();
             paymentSystem.ProcessCashPayment(100, 60, "USD");

           
            var advancedPaymentSystem = new PaymentSystemFacadeWithExtension();

            advancedPaymentSystem.AddExchangeRate("USD", 1.0m);
            advancedPaymentSystem.AddExchangeRate("AED", 3.76m);
            advancedPaymentSystem.AddCashReserve("USD", 50);
            advancedPaymentSystem.AddCashReserve("AED", 200);

            advancedPaymentSystem.UseCashStrategy();
            advancedPaymentSystem.ProcessPayment(100, 70, "USD", "Cash");

            advancedPaymentSystem.PrintLog();

            

        }
    }
}
