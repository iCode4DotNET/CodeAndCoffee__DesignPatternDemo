using Services;
using Strategies.Payment;

namespace Factories
{
    public class PaymentFactory
    {
        private readonly CashReserveManager _cashReserveManager;
        private readonly PaybackStrategySelector _strategySelector;
        private readonly Logger _logger;

        public PaymentFactory(CashReserveManager cashReserveManager, PaybackStrategySelector strategySelector, Logger logger)
        {
            _cashReserveManager = cashReserveManager;
            _strategySelector = strategySelector;
            _logger = logger;
        }

        public IPaymentStrategy GetPaymentMethod(string method)
        {
            return method.ToLower() switch
            {
                "cash" => new CashPaymentStrategy(_cashReserveManager, _strategySelector, _logger),
                "card" => new CardPaymentStrategy(_logger),
                _ => throw new ArgumentException($"Unsupported payment method: {method}")
            };
        }
    }
}
