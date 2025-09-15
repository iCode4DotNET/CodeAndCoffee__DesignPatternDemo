using Strategies.PayBack;

namespace Services
{
    public class CashPaymentProcessor
    {
        private readonly CashReserveManager _cashReserveManager;
        private readonly PaybackStrategySelector _strategySelector;
        private readonly Logger _logger;

        public CashPaymentProcessor(CashReserveManager cashReserveManager, PaybackStrategySelector strategySelector, Logger logger)
        {
            _cashReserveManager = cashReserveManager;
            _strategySelector = strategySelector;
            _logger = logger;
        }

        public void ProcessPayment(decimal paidAmount, decimal totalPrice, string paidCurrency)
        {
            Console.WriteLine($"You Paid {paidAmount} for a Product with Price {totalPrice} in {paidCurrency} !");

            ICashPayBackStrategy strategy = _strategySelector.SelectStrategy(paidAmount, totalPrice, paidCurrency, out string preferredCurrency);

            var (paybackAmount, paybackCurrency) = strategy.CalculatePayback(paidAmount, totalPrice, paidCurrency, preferredCurrency);

            _cashReserveManager.DeductCash(paybackCurrency, paybackAmount);

            _logger.LogTransaction("Payback", paybackCurrency, paybackAmount);

            Console.WriteLine($"Payback: {paybackAmount} {paybackCurrency}");
        }
    }

}