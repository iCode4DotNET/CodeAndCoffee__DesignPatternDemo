using Factory;
using Services;

namespace Part08
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");

            CashReserveManager cashReserveManager = new();
            cashReserveManager.AddCash("USD", 50);
            cashReserveManager.AddCash("AED", 200);
            cashReserveManager.AddCash("EUR", 0);
            cashReserveManager.AddCash("GBP", 10);


            cashReserveManager.DisplayBalance();

            Dictionary<string, decimal> exchangeRates = new() { { "USD", 1.0m }, { "AED", 3.67m }, { "EUR", 0.85m }, { "GBP", 0.5m } };


            var converterFactory = new CurrencyConverterFactory(exchangeRates);

            var payBackCurrency = new PayBackCurrencyResolver(cashReserveManager, converterFactory);

            var paybackStrategy = new PaybackStrategySelector(payBackCurrency, converterFactory);

            var processor = new CashPaymentProcessor(cashReserveManager, paybackStrategy);


            try
            {
                processor.ProcessPayment(paidAmount: 100, totalPrice: 99, paidCurrency: "GBP");
                processor.ProcessPayment(paidAmount: 100, totalPrice: 80, paidCurrency: "USD");
                processor.ProcessPayment(paidAmount: 100, totalPrice: 65, paidCurrency: "USD");
                processor.ProcessPayment(paidAmount: 100, totalPrice: 70, paidCurrency: "USD");
                processor.ProcessPayment(paidAmount: 100, totalPrice: 10, paidCurrency: "USD");

            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine(ex.Message);
                Console.ResetColor();
            }

            Console.WriteLine("See you soon :-) ");

            cashReserveManager.DisplayBalance();


            Console.WriteLine("Demo for GBP");
            decimal paybackAmount = 100; 
            string targetCurrency = "GBP";

            var converter = converterFactory.GetConverter(targetCurrency);
            decimal convertedAmount = converter.Convert(paybackAmount);

            Console.WriteLine($"Payback in {targetCurrency}: {convertedAmount}");


        }
    }
}