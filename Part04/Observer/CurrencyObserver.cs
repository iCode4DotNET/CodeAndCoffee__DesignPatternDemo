namespace Observer
{
    public class CurrencyObserver : ICurrencyObserver
    {
        private string _name;
        public CurrencyObserver(string name) => _name = name;

        public void Update(decimal newRate)
        {
            Console.WriteLine($"{_name} received updated exchange rate: {newRate}");
        }
    }
}