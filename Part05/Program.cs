using Factories;
using Models;
using Observer;
using Strategies;

namespace Part05
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");

            #region [ Strategy ]
            var product = new Product { Id = 1, Name = "Laptop", BasePrice = 1000 };

            Console.WriteLine($"Price in USD: {product.GetPrice(new USDConverter())}");

            var strategyEur = new EURConverter();
            Console.WriteLine($"Price in EUR: {product.GetPrice(strategyEur)}");

            var strategyAED = new DirhamConverter();
            Console.WriteLine($"Price in Dirham: {product.GetPrice(strategyAED)}");
            #endregion

            #region [ Factory ]
            IPayment paymentMethod = PaymentFactory.CreatePayment("CreditCard");
            paymentMethod.ProcessPayment(product.BasePrice, strategyEur);
            paymentMethod.ProcessPayment(product.BasePrice, strategyAED); 
            #endregion

            Console.ReadKey();
            Console.Clear();

            #region [ Observer ]
            var currencySubject = new CurrencySubject();

            USDConverter usdStrategy = new ();
            EURConverter eurStrategy = new ();
            DirhamConverter aedStrategy = new();

            currencySubject.Attach(usdStrategy);
            currencySubject.Attach(eurStrategy);
            currencySubject.Attach(aedStrategy);


            Product laptop = new Product { Id = 1, Name = "Laptop", BasePrice = 1000 };

            Console.WriteLine("Prices before change : ");

            Console.WriteLine($"Price in USD: {laptop.GetPrice(usdStrategy)}");
            Console.WriteLine($"Price in EUR: {laptop.GetPrice(eurStrategy)}");
            Console.WriteLine($"Price in EUR: {laptop.GetPrice(aedStrategy)}");

            currencySubject.SetExchangeRate(0.5m);

            Console.WriteLine("Prices after change : ");

            Console.WriteLine($"Price in USD: {laptop.GetPrice(usdStrategy)}");
            Console.WriteLine($"Price in EUR: {laptop.GetPrice(eurStrategy)}");
            Console.WriteLine($"Price in EUR: {laptop.GetPrice(aedStrategy)}");

            #endregion
        }
    }
}