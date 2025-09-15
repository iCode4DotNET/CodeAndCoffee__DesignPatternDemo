namespace Observer
{
    public interface ICurrencyObserver
    {
        void Update(decimal newRate);
    }
}
