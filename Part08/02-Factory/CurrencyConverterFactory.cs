using Strategies.Converter;
using System;
using System.Collections.Generic;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Factory
{
    public class CurrencyConverterFactory
    {
        #region [ Prebuilt Converter Classes ]

        //Custom logic per currency,
        //External integrations, 
        //Advanced behaviors

        private readonly Dictionary<string, ICurrencyStrategy> _converters = new();

        public CurrencyConverterFactory()
        {
            _converters["USD"] = new USDConverter();
            _converters["AED"] = new DirhamConverter();
            _converters["EUR"] = new EURConverter();

        }
        #endregion

        #region [ Dictionary-based Factory ]

        //Rate-driven,
        //Configurable,
        //Simplicity

        private readonly Dictionary<string, decimal> _exchangeRates = new();

       
        public CurrencyConverterFactory(Dictionary<string, decimal> exchangeRates)
        {
            _exchangeRates = exchangeRates;
        }
        #endregion

        //public ICurrencyStrategy GetConverter_(string currency)
        //{
        //    if (!_converters.ContainsKey(currency))
        //        throw new ArgumentException($"Unsupported currency: {currency}");

        //    return _converters[currency];
        //}

        //public ICurrencyStrategy GetConverter(string currencyCode)
        //{
        //    if (!_exchangeRates.ContainsKey(currencyCode))
        //        throw new ArgumentException($"Exchange rate not found for currency: {currencyCode}");

        //    ICurrencyStrategy result = new GenericCurrencyConverter(currencyCode, _exchangeRates[currencyCode]);
        //    return result;
        //}

        public ICurrencyStrategy GetConverter(string currencyCode)
        {
            if (!_exchangeRates.ContainsKey(currencyCode))
                throw new ArgumentException($"Exchange rate not found for currency: {currencyCode}");

            decimal rate = _exchangeRates[currencyCode];

            if (currencyCode == "GBP")
                return new GBPConverter(currencyCode, rate);

            return new GenericCurrencyConverter(currencyCode, rate);
        }
    }
}