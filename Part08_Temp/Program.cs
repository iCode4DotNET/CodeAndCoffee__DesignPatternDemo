namespace Part08_Temp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var cashReserveManager = new CashReserveManager();
            var resolver = new PayBackCurrencyResolver(cashReserveManager);
            var selector = new PaybackStrategySelector(resolver);

            cashReserveManager.DisplayBalance();

            RunScenario(selector, cashReserveManager, paidAmount: 120, totalPrice: 30, paidCurrency: "USD");
            RunScenario(selector, cashReserveManager, paidAmount: 100, totalPrice: 95, paidCurrency: "EUR");
            RunScenario(selector, cashReserveManager, paidAmount: 200, totalPrice: 140, paidCurrency: "AED");
            RunScenario(selector, cashReserveManager, paidAmount: 80, totalPrice: 60, paidCurrency: "USD");
            RunScenario(selector, cashReserveManager, paidAmount: 150, totalPrice: 90, paidCurrency: "EUR");

            cashReserveManager.DisplayBalance();

        }

        static void RunScenario(PaybackStrategySelector selector, CashReserveManager cashReserveManager, decimal paidAmount, decimal totalPrice, string paidCurrency)
        {
            Console.WriteLine("--------------------------------------------------");
            Console.WriteLine($"Paid: {paidAmount} {paidCurrency}, Price: {totalPrice}");

            var strategy = selector.SelectStrategy(paidAmount, totalPrice, paidCurrency, out string resolvedCurrency);
            var result = strategy.CalculatePayback(paidAmount, totalPrice, paidCurrency, resolvedCurrency);

            Console.WriteLine($"Payback: {result.amount} {result.currency}");
            cashReserveManager.DeductCash(result.currency, result.amount);
        }
    }

}
