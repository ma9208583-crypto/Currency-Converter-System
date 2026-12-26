using System;
using System.Collections.Generic;
using System.Linq;
using CurrencyConverterApp.Models;

namespace CurrencyConverterApp.Services
{
    public class HistoricalAnalysisService
    {
        public List<Tuple<DateTime, decimal>> GetCurrencyHistory(
            SortedList<DateTime, ExchangeRateData> archive,
            string currencyCode,
            DateTime startDate,
            DateTime endDate)
        {
            if (archive == null)
                throw new ArgumentNullException("archive");

            if (string.IsNullOrWhiteSpace(currencyCode))
                throw new ArgumentException("رمز العملة غير صحيح");

            if (currencyCode == "USD")
                throw new ArgumentException(
                    "يرجى اختيار عملة غير الدولار");

            if (startDate.Date > endDate.Date)
                throw new ArgumentException(
                    "تاريخ البداية يجب أن يسبق تاريخ النهاية");

            List<Tuple<DateTime, decimal>> history =
                new List<Tuple<DateTime, decimal>>();

            foreach (KeyValuePair<DateTime, ExchangeRateData> item
                in archive)
            {
                if (item.Key.Date < startDate.Date ||
                    item.Key.Date > endDate.Date)
                    continue;

                if (item.Value.Rates != null &&
                    item.Value.Rates.ContainsKey(currencyCode))
                {
                    decimal rate = item.Value.Rates[currencyCode];

                    history.Add(Tuple.Create(item.Key, rate));
                }
            }

            return history;
        }

        public decimal GetHighestRate(
            List<Tuple<DateTime, decimal>> history)
        {
            if (history == null || history.Count == 0)
                throw new InvalidOperationException(
                    "لا توجد بيانات للتحليل");

            return history.Max(x => x.Item2);
        }

        public decimal GetLowestRate(
            List<Tuple<DateTime, decimal>> history)
        {
            if (history == null || history.Count == 0)
                throw new InvalidOperationException(
                    "لا توجد بيانات للتحليل");

            return history.Min(x => x.Item2);
        }

        public decimal GetAverageRate(
            List<Tuple<DateTime, decimal>> history)
        {
            if (history == null || history.Count == 0)
                throw new InvalidOperationException(
                    "لا توجد بيانات للتحليل");

            return history.Average(x => x.Item2);
        }
    }
}
