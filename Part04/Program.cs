using Observer;

namespace Part04
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");

            var subject = new CurrencySubject();

            var observer1 = new CurrencyObserver("EURO");
            var observer2 = new CurrencyObserver("Dirham");

            subject.Attach(observer1);
            subject.Attach(observer2);

            subject.SetExchangeRate(0.5m);
        }
    }
}
