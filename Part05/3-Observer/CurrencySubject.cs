using Strategies;

namespace Observer
{
    public class CurrencySubject
    {
        private List<ICurrencyStrategy> _observers = new();
        private decimal _exchangeRate;

        public void Attach(ICurrencyStrategy observer) => _observers.Add(observer);
        public void Detach(ICurrencyStrategy observer) => _observers.Remove(observer);

        public void SetExchangeRate(decimal rate)
        {
            _exchangeRate = rate;
            Notify();
        }

        private void Notify()
        {
            foreach (ICurrencyStrategy observer in _observers)
            {
                observer.UpdateExchangeRate(_exchangeRate);
            }
        }
    }
}