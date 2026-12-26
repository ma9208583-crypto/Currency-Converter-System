using System;
using System.Collections.Generic;
using System.IO;
using CurrencyConverterApp.Models;

namespace CurrencyConverterApp.Services
{
    public class RateArchiveService : IExchangeRateProvider
    {
        private SortedList<DateTime, ExchangeRateData> archive;

        private IFileStorage fileStorage;

        public List<string> LoadErrors { get; private set; }

        public RateArchiveService()
            : this(new JsonFileService())
        {
        }

        public RateArchiveService(IFileStorage fileStorage)
        {
            if (fileStorage == null)
                throw new ArgumentNullException(nameof(fileStorage));

            archive = new SortedList<DateTime, ExchangeRateData>();
            this.fileStorage = fileStorage;
            LoadErrors = new List<string>();
        }

        public void LoadFile(string filePath)
        {
            ExchangeRateData data =
                fileStorage.ReadExchangeRateFile(filePath);

            if (archive.ContainsKey(data.Date.Date))
                throw new InvalidDataException(
                    "يوجد ملف أسعار مسجل لهذا التاريخ مسبقاً");

            archive.Add(data.Date.Date, data);
        }

        public void LoadFolder(string folderPath)
        {
            if (!Directory.Exists(folderPath))
                throw new DirectoryNotFoundException(
                    "مجلد ملفات الأسعار غير موجود");

            archive.Clear();
            LoadErrors.Clear();

            string[] files = Directory.GetFiles(
                folderPath, "*.json");

            foreach (string file in files)
            {
                try
                {
                    LoadFile(file);
                }
                catch (Exception ex)
                {
                    LoadErrors.Add(
                        Path.GetFileName(file) + ": " + ex.Message);
                }
            }
        }

        public SortedList<DateTime, ExchangeRateData> GetArchive()
        {
            return new SortedList<DateTime, ExchangeRateData>(archive);
        }

        public ExchangeRateData GetLatestRates()
        {
            if (archive.Count == 0)
                return null;

            return archive.Values[archive.Count - 1];
        }

        public int GetArchiveCount()
        {
            return archive.Count;
        }
    }
}
