namespace Strategies
{
    public class USDConverter : ICurrencyStrategy
    {
        public decimal Convert(decimal amount) => amount * 1.0m;
    }
}