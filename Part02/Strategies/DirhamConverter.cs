namespace Strategies
{
    public class DirhamConverter : ICurrencyStrategy
    {
        public decimal Convert(decimal amount)
        {
            return amount * 3.67m;
        }
    }
}
