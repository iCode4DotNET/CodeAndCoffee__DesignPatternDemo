namespace Strategies
{
    public interface ICurrencyStrategy
    {
        decimal Convert(decimal amount);
    }
}