namespace Strategies.Converter
{
    public interface ICurrencyStrategy
    {
        decimal Convert(decimal amount);
        void UpdateExchangeRate(decimal newRate);
    }

}