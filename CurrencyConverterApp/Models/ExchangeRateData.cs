using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace CurrencyConverterApp.Models
{
    public class ExchangeRateData
    {
        [JsonProperty("date")]
        public DateTime Date { get; set; }

        [JsonProperty("base")]
        public string BaseCurrency { get; set; }

        [JsonProperty("rates")]
        public Dictionary<string, decimal> Rates { get; set; }

        public ExchangeRateData()
        {
            BaseCurrency = "USD";
            Rates = new Dictionary<string, decimal>();
        }
    }
}
