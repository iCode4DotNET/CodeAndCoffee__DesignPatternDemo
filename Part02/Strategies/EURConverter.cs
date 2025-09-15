namespace Strategies
{
    public class EURConverter : ICurrencyStrategy
    {
        public decimal Convert(decimal amount)
        {
            return amount * 0.85m;
        }
    }
}
