namespace Observers
{
    public class SmsNotifier : IPaymentObserver
    {
        public void Notify(string message)
        {
            Console.WriteLine($"SMS sent: {message}");
        }
    }
}
