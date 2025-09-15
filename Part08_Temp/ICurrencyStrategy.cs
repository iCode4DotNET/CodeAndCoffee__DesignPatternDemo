namespace Part08_Temp
{
    public interface ICurrencyStrategy
    {
        decimal Convert(decimal amount);
    }

    public class USDConverter : ICurrencyStrategy
    {
        public decimal Convert(decimal amount) => amount * 1.0m;
    }

    public class DirhamConverter : ICurrencyStrategy
    {
        public decimal Convert(decimal amount) => amount * 3.67m;
    }

    public class EURConverter : ICurrencyStrategy
    {
        public decimal Convert(decimal amount) => amount * 0.85m;
    }

}
