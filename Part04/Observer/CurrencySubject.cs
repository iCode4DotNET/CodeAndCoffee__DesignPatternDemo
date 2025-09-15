namespace Observer
{
    public class CurrencySubject
    {
        private List<ICurrencyObserver> _observers = [];
        private decimal _exchangeRate;

        public void Attach(ICurrencyObserver observer) => _observers.Add(observer);
        public void Detach(ICurrencyObserver observer) => _observers.Remove(observer);

        public void SetExchangeRate(decimal rate)
        {
            _exchangeRate = rate;
            Notify();
        }

        private void Notify()
        {
            foreach (var observer in _observers)
            {
                observer.Update(_exchangeRate);
            }
        }
    }
}