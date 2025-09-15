namespace Services
{
    public class CashReserveManager
    {
        private Dictionary<string, decimal> _cashReserves = new();
        private readonly Logger _logger;
        public CashReserveManager(Logger logger)
        {
            _logger = logger;
        }

        public void AddCash(string currency, decimal amount)
        {
            if (_cashReserves.ContainsKey(currency))
                _cashReserves[currency] += amount;
            else
                _cashReserves[currency] = amount;

            _logger.LogTransaction("AddCash", currency, amount);
        }

        public bool HasEnoughCash(string currency, decimal amount)
        {
            return _cashReserves.ContainsKey(currency) && _cashReserves[currency] >= amount;
        }

        public void DeductCash(string currency, decimal amount)
        {
            if (HasEnoughCash(currency, amount))
            {
                _cashReserves[currency] -= amount;
                _logger.LogTransaction("DeductCash", currency, amount);
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine($"After the {amount} {currency} is deducted, Now, the Store has {_cashReserves[currency]} in {currency}");
                Console.WriteLine($"Deducted {amount} from {currency}. Remaining: {_cashReserves[currency]}");
                Console.ResetColor();
            }
        }

        public string GetAvailableCurrency()
        {
            return _cashReserves.OrderByDescending(c => c.Value).FirstOrDefault().Key;
        }

        public List<string> GetAvailableCurrencies()
        {
            return _cashReserves.Where(pair => pair.Value > 0).Select(pair => pair.Key).ToList();
        }

        public void DisplayBalance()
        {
            foreach (var item in _cashReserves.Keys)
            {
                Console.WriteLine($"{item} : {_cashReserves[item]}");
            }
        }
    }

}
