namespace Observers
{
    public class PaymentNotifier
    {
        private List<IPaymentObserver> _observers = new();

        public void Attach(IPaymentObserver observer) => _observers.Add(observer);
        public void Detach(IPaymentObserver observer) => _observers.Remove(observer);

        public void NotifyObservers(string message)
        {
            foreach (var observer in _observers)
            {
                observer.Notify(message);
            }
        }
    }
}