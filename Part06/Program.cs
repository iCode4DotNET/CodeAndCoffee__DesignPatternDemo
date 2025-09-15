using Strategies.Converter;
using Strategies.PayBack;

namespace Part06
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");

            ICashPayBackStrategy sameCurrencyStrategy = new SameCurrencyPayback();
            CashPaymentProcessor processor = new(sameCurrencyStrategy);
            processor.ProcessPayment(paidAmount: 100, totalPrice: 80, paidCurrency: "USD", preferredCurrency: null);

            ICurrencyStrategy aedConverter = new DirhamConverter();
            ICashPayBackStrategy multiCurrencyStrategy = new MultiCurrencyPayback(aedConverter);
            CashPaymentProcessor cashPaymentProcessor = new(multiCurrencyStrategy);
            cashPaymentProcessor.ProcessPayment(paidAmount: 100, totalPrice: 80, paidCurrency: "USD", preferredCurrency: "AED");


            ICurrencyStrategy euroConverter = new EURConverter();
            multiCurrencyStrategy = new MultiCurrencyPayback(euroConverter);
            cashPaymentProcessor = new(multiCurrencyStrategy);
            cashPaymentProcessor.ProcessPayment(paidAmount: 100, totalPrice: 80, paidCurrency: "USD", preferredCurrency: "Euro");

        }
    }
}