using Strategies.Converter;

namespace Services
{
    public class CashPaymentProcessor
    {
        private readonly CashReserveManager _cashReserveManager;
        private readonly ICurrencyStrategy? _currencyStrategy;

        public CashPaymentProcessor(CashReserveManager cashReserveManager)
        {
            _cashReserveManager = cashReserveManager;
        }

        public CashPaymentProcessor(ICurrencyStrategy currencyStrategy, CashReserveManager cashReserveManager)
        {
            _currencyStrategy = currencyStrategy;
            _cashReserveManager = cashReserveManager;
        }

        public void ProcessPayment(decimal paidAmount, decimal totalPrice, string paidCurrency, string preferredCurrency)
        {
            decimal paybackAmount = paidAmount - totalPrice;

            if (_cashReserveManager.HasEnoughCash(paidCurrency, paybackAmount))
            {
                _cashReserveManager.DeductCash(paidCurrency, paybackAmount);
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"The Store Has Enough Cash, So Payback Amount is: {paybackAmount} in {paidCurrency}");
                Console.ResetColor();
            }
            else
            {
                decimal convertedAmount = _currencyStrategy.Convert(paybackAmount);

                _cashReserveManager.DeductCash("AED", convertedAmount);
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"The store doesn not have enough Cash in {paidCurrency}, So Payback Amount is : {convertedAmount} in AED !");
                Console.ResetColor();
            }
        }
    }
}