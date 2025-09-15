using Strategies;

namespace Models
{
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public decimal BasePrice { get; set; }

        public decimal GetPrice(ICurrencyStrategy strategy)
        {
            return strategy.Convert(BasePrice);
        }
    }
}