using System;
using System.IO;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using CurrencyConverterApp.Models;

namespace CurrencyConverterApp.Services
{
    public class JsonFileService : IFileStorage
    {
        public ExchangeRateData ReadExchangeRateFile(string filePath)
        {
            if (string.IsNullOrWhiteSpace(filePath))
                throw new ArgumentException("مسار الملف غير صحيح");

            if (!File.Exists(filePath))
                throw new FileNotFoundException(
                    "ملف الأسعار غير موجود", filePath);

            string json = File.ReadAllText(filePath);

            JObject jsonObject;

            try
            {
                jsonObject = JObject.Parse(json);
            }
            catch (JsonException)
            {
                throw new InvalidDataException(
                    "محتوى ملف JSON غير صالح");
            }

            if (!jsonObject.TryGetValue("base", out _))
                throw new InvalidDataException(
                    "ملف الأسعار لا يحتوي على العملة الأساسية");

            ExchangeRateData data =
                jsonObject.ToObject<ExchangeRateData>();

            if (data == null)
                throw new InvalidDataException(
                    "محتوى ملف JSON غير صالح");

            if (data.Date == DateTime.MinValue)
                throw new InvalidDataException(
                    "تاريخ ملف الأسعار غير صالح");

            if (data.BaseCurrency != "USD")
                throw new InvalidDataException(
                    "العملة الأساسية يجب أن تكون USD");

            if (data.Rates == null || data.Rates.Count == 0)
                throw new InvalidDataException(
                    "لا توجد أسعار عملات في الملف");

            if (!data.Rates.ContainsKey("USD") ||
                data.Rates["USD"] != 1m)
                throw new InvalidDataException(
                    "يجب أن يكون سعر USD يساوي 1");

            foreach (var rate in data.Rates)
            {
                if (string.IsNullOrWhiteSpace(rate.Key))
                    throw new InvalidDataException(
                        "يوجد رمز عملة غير صالح");

                if (rate.Value <= 0)
                    throw new InvalidDataException(
                        "سعر العملة " + rate.Key +
                        " يجب أن يكون أكبر من صفر");
            }

            return data;
        }
    }
}
