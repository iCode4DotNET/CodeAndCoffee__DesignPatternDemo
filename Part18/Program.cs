using Adapters.BankA;
using Builder;
using Observers;
using Services;
using Strategies.PayBack;

namespace Part18
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");

            var logger = new Logger();

            var pipeline = new PaymentPipelineBuilder()
                            .WithLogger(logger)
                            .WithInitialCash("USD", 50)
                            .WithInitialCash("AED", 200)
                            .WithExchangeRate("USD", 1.0m)
                            .WithExchangeRate("AED", 3.76m)
                            .WithCashPaymentStrategy()
                            .DecorateWithSecure()
                            .DecorateWithReceipt()
                            .DecorateWithPaymentFee()
                            .WithNotifier(new EmailNotifier())
                            .WithNotifier(new SmsNotifier())
                            .WithBankGateway(new BankAAdapter(new BankAService()))
                            .WithPaybackStrategy(new SameCurrencyPayback())
                            .Build();

            pipeline.Execute(new Shared.PaymentContext(100, 60, "USD", "Cash"));

            logger.PrintHistory();
        }
    }
}
