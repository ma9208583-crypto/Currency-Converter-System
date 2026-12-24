using System;

namespace CurrencyConverterApp.Models
{
    public class CurrencyRate
    {
        public string Code { get; set; }

        public string CurrencyName { get; set; }

        public decimal Rate { get; set; }

        public CurrencyRate()
        {
        }

        public CurrencyRate(string code, string currencyName, decimal rate)
        {
            Code = code;
            CurrencyName = currencyName;
            Rate = rate;
        }
    }
}
