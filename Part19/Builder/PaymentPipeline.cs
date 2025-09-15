using Adapters;
using Observers;
using Services;
using Shared;
using Strategies.PayBack;
using Strategies.Payment;

namespace Builder
{
    public class PaymentPipeline
    {
        public IPaymentStrategy CashOrCardStrategy { get; set; }
        public ICashPayBackStrategy PaybackStrategy { get; set; }
        public IBankGateway BankGateway { get; set; }
        public List<IPaymentObserver> Notifiers { get; set; } = new();
        public string? PreferredCurrency { get; set; }

        public Logger Logger;
        public Dictionary<string, decimal> ExchangeRates = new();
        public CashReserveManager ReserveManager;

        public void Execute(Shared.PaymentContext payment)
        {
            CashOrCardStrategy.ProcessPayment(payment);

            if (payment.PaymentMethod == "Cash" && payment.PaidAmount > payment.FinalPrice)
            {
                var payback = PaybackStrategy.CalculatePayback(
                    payment.PaidAmount,
                    payment.FinalPrice,
                    payment.Currency,
                    PreferredCurrency
                );
                Console.WriteLine($"Payback: {payback.amount} {payback.currency}");
            }
            else
            {
                Console.WriteLine("No payback applicable for this payment method.");
            }

            foreach (IPaymentObserver notifier in Notifiers)
            {
                notifier.Notify(new PaymentInfo(payment).ToString());
            }
        }
    }
}