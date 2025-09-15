using Services;
using Shared;
using Strategies.PayBack;

namespace Strategies.Payment
{
    public class CashPaymentStrategy : IPaymentStrategy
    {
        private readonly CashReserveManager _cashReserveManager;
        private readonly PaybackStrategySelector _strategySelector;
        private readonly Logger _logger;

        public CashPaymentStrategy(CashReserveManager cashReserveManager, PaybackStrategySelector strategySelector, Logger logger)
        {
            _cashReserveManager = cashReserveManager;
            _strategySelector = strategySelector;
            _logger = logger;
        }

        public void ProcessPayment(decimal paidAmount, decimal basePrice, string paidCurrency)
        {
            Console.WriteLine($"You Paid {paidAmount} for a Product with Price {basePrice} in {paidCurrency} Via Cash !");

            decimal discountedPrice = ApplyCashDiscount(basePrice);
            decimal paybackAmount = basePrice - discountedPrice;

            ICashPayBackStrategy strategy = _strategySelector.SelectStrategy(paidAmount, discountedPrice, paidCurrency, out string preferredCurrency);
            var (finalPayback, paybackCurrency) = strategy.CalculatePayback(paidAmount, discountedPrice, paidCurrency, preferredCurrency);

            _cashReserveManager.DeductCash(paybackCurrency, finalPayback);
            _logger.LogTransaction("Payback", paybackCurrency, finalPayback);

            Console.WriteLine($"Cash Payment: {paidAmount} {paidCurrency}");
            Console.WriteLine($"Payback: {finalPayback} {paybackCurrency}");
        }

        private static decimal ApplyCashDiscount(decimal basePrice)
        {
            const decimal discountRate = 0.02m;
            return basePrice * (1 - discountRate);
        }

        public void ProcessPayment(PaymentContext context)
        {
            Console.WriteLine($"Cash Payment: {context.FinalPrice} {context.Currency}");
            _logger.LogTransaction("Cash Payment", context.Currency, context.FinalPrice);
        }
    }
}