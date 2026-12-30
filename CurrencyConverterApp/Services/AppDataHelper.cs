using System;
using System.Collections.Generic;
using System.IO;
using System.Windows.Forms;
using CurrencyConverterApp.Models;

namespace CurrencyConverterApp.Services
{
    // المصدر الموحد لمسار مجلد Data وأسماء العملات العربية
    public static class AppDataHelper
    {
        private static readonly Dictionary<string, string> currencyNames =
            new Dictionary<string, string>
            {
                { "AED", "درهم إماراتي" },
                { "BHD", "دينار بحريني" },
                { "EGP", "جنيه مصري" },
                { "ILS", "شيكل" },
                { "JOD", "دينار أردني" },
                { "KWD", "دينار كويتي" },
                { "OMR", "ريال عماني" },
                { "QAR", "ريال قطري" },
                { "SAR", "ريال سعودي" },
                { "TRY", "ليرة تركية" },
                { "USD", "دولار أمريكي" }
            };

        // تحديد مسار Data حسب بيئة التشغيل
        public static string GetDataFolder()
        {
            string startupFolder = Application.StartupPath;

            DirectoryInfo startupDirectory =
                new DirectoryInfo(startupFolder);

            bool runningFromVisualStudio =
                startupDirectory.Name.Equals(
                    "Debug", StringComparison.OrdinalIgnoreCase) ||
                startupDirectory.Name.Equals(
                    "Release", StringComparison.OrdinalIgnoreCase);

            if (runningFromVisualStudio &&
                startupDirectory.Parent != null &&
                startupDirectory.Parent.Name.Equals(
                    "bin", StringComparison.OrdinalIgnoreCase))
            {
                return Path.GetFullPath(
                    Path.Combine(startupFolder, @"..\..\Data"));
            }

            return Path.Combine(startupFolder, "Data");
        }

        // الاسم العربي للعملة، أو رمزها إن لم يكن معروفاً
        public static string GetCurrencyName(string currencyCode)
        {
            string currencyName;

            if (currencyCode != null &&
                currencyNames.TryGetValue(
                    currencyCode, out currencyName))
            {
                return currencyName;
            }

            return currencyCode;
        }

        // قراءة ملفات مجلد Data داخل مزود الأسعار
        public static void LoadArchive(IExchangeRateProvider provider)
        {
            if (provider == null)
                throw new ArgumentNullException(nameof(provider));

            string dataFolder = GetDataFolder();

            Directory.CreateDirectory(dataFolder);

            provider.LoadFolder(dataFolder);
        }

        // إنشاء مزود أسعار مستقل عند فتح نافذة دون مزود مشترك
        public static IExchangeRateProvider CreateLoadedRateProvider()
        {
            IExchangeRateProvider provider = new RateArchiveService();

            try
            {
                LoadArchive(provider);
            }
            catch
            {
                // يبقى الأرشيف فارغاً وتعرض النافذة رسالة عدم توفر البيانات
            }

            return provider;
        }
    }
}
