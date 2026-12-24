using System;
using System.Collections.Generic;
using CurrencyConverterApp.Models;

namespace CurrencyConverterApp.Services
{
    public class CurrencyRateService
    {
        private Dictionary<string, decimal> rates;

        public CurrencyRateService()
        {
            rates = new Dictionary<string, decimal>();
        }

        public void SetRates(Dictionary<string, decimal> newRates)
        {
            if (newRates == null)
                throw new ArgumentNullException("newRates");

            rates = new Dictionary<string, decimal>(newRates);
        }

        public decimal GetRate(string currencyCode)
        {
            if (string.IsNullOrWhiteSpace(currencyCode))
                throw new ArgumentException("رمز العملة غير صحيح");

            if (!rates.ContainsKey(currencyCode))
                throw new KeyNotFoundException("العملة غير موجودة");

            return rates[currencyCode];
        }

        public bool HasRates()
        {
            return rates.Count > 0;
        }

        public Dictionary<string, decimal> GetAllRates()
        {
            return new Dictionary<string, decimal>(rates);
        }
    }
}
