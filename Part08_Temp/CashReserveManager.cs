namespace Part08_Temp
{
    public class CashReserveManager
    {
        private readonly Dictionary<string, decimal> _reserves = new()
    {
        { "USD", 100 },
        { "AED", 300 },
        { "EUR", 50 }
    };

        public bool HasEnoughCash(string currency, decimal amount)
        {
            return _reserves.ContainsKey(currency) && _reserves[currency] >= amount;
        }

        public List<string> GetAvailableCurrencies()
        {
            return _reserves.Keys.ToList();
        }

        public void DeductCash(string currency, decimal amount)
        {
            if (HasEnoughCash(currency, amount))
            {
                _reserves[currency] -= amount;
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine($"After the {amount} {currency} is deducted, Now, the Store has {_reserves[currency]} in {currency}");
                Console.ResetColor();
            }
        }

        public void DisplayBalance()
        {
            foreach (var item in _reserves.Keys)
            {
                Console.WriteLine($"{item} : {_reserves[item]}");
            }
        }
    }

}
