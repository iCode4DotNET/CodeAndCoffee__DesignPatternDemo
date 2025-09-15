namespace Strategies
{
    public interface ICurrencyStrategy
    {
        decimal Convert(decimal amount);
        void UpdateExchangeRate(decimal newRate);
    }
}