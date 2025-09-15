using Adapters;
using Adapters.BankA;
using Adapters.BankB;

namespace Part13
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");

            BankAService serviceA = new();
            IBankGateway bankA = new BankAAdapter(serviceA);
            bankA.ProcessBankPayment(100, "USD");


            BankBService serviceB = new();
            IBankGateway bankB = new BankBAdapter(serviceB);
            bankB.ProcessBankPayment(200, "AED");


            bankA = Factory.BankGatewayFactory.GetGateway("bankA");
            bankA.ProcessBankPayment(10, "USD");


            bankB = Factory.BankGatewayFactory.GetGateway("bankB");
            bankB.ProcessBankPayment(20, "AED");

        }
    }
}
