using Strategies;

namespace Part02
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");

            var context = new CurrencyContext(new USDConverter());
            Console.WriteLine(context.ConvertAmount(100));

            context = new CurrencyContext(new EURConverter());
            Console.WriteLine(context.ConvertAmount(100));

            context = new CurrencyContext(new DirhamConverter());
            Console.WriteLine(context.ConvertAmount(100));
        }
    }
}