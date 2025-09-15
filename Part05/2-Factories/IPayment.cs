using Strategies;

namespace Factories
{
    public interface IPayment
    {
        //before : void ProcessPayment(decimal amount);
        void ProcessPayment(decimal amount, ICurrencyStrategy strategy);
    }
}