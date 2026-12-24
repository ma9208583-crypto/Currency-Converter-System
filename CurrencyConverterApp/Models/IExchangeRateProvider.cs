using System;
using System.Collections.Generic;

namespace CurrencyConverterApp.Models
{
    public interface IExchangeRateProvider
    {
        void LoadFolder(string folderPath);

        ExchangeRateData GetLatestRates();

        SortedList<DateTime, ExchangeRateData> GetArchive();

        int GetArchiveCount();
    }
}