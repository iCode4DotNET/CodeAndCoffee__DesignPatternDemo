namespace Strategies
{
    public class USDConverter : ICurrencyStrategy
    {
        private decimal _exchangeRate = 1.0m;

        public decimal Convert(decimal amount) => amount * _exchangeRate;

        public void UpdateExchangeRate(decimal newRate)
        {
            Console.WriteLine("The USD is Default Currency and Does not Change !!");
        }
    }
}