using System;
using System.Collections.Generic;
using System.IO;
using CurrencyConverterApp.Models;

namespace CurrencyConverterApp.Services
{
    // استيراد ملف واحد أو عدة ملفات أسعار إلى مجلد Data
    public class RateImportService
    {
        private IFileStorage fileStorage;

        public RateImportService()
            : this(new JsonFileService())
        {
        }

        public RateImportService(IFileStorage fileStorage)
        {
            if (fileStorage == null)
                throw new ArgumentNullException(nameof(fileStorage));

            this.fileStorage = fileStorage;
        }

        public ImportResult ImportFiles(
            IEnumerable<string> filePaths,
            string dataFolder,
            IExchangeRateProvider provider)
        {
            if (filePaths == null)
                throw new ArgumentNullException(nameof(filePaths));

            if (string.IsNullOrWhiteSpace(dataFolder))
                throw new ArgumentException("مسار مجلد Data غير صحيح");

            if (provider == null)
                throw new ArgumentNullException(nameof(provider));

            ImportResult result = new ImportResult();
            List<string> copiedFiles = new List<string>();

            Directory.CreateDirectory(dataFolder);

            // التواريخ الموجودة في الأرشيف والمستوردة في هذه العملية
            HashSet<DateTime> knownDates = new HashSet<DateTime>();

            foreach (DateTime date in provider.GetArchive().Keys)
            {
                knownDates.Add(date.Date);
            }

            foreach (string filePath in filePaths)
            {
                string fileName = Path.GetFileName(filePath);

                try
                {
                    // التحقق من محتوى الملف
                    ExchangeRateData data =
                        fileStorage.ReadExchangeRateFile(filePath);

                    DateTime fileDate = data.Date.Date;

                    if (knownDates.Contains(fileDate))
                    {
                        throw new InvalidDataException(
                            "يوجد ملف في الأرشيف بتاريخ " +
                            fileDate.ToString("dd-MM-yyyy") +
                            " ولا يمكن استيراد تاريخ مكرر.");
                    }

                    string sourcePath = Path.GetFullPath(filePath);

                    string destinationPath = Path.GetFullPath(
                        Path.Combine(dataFolder, fileName));

                    bool alreadyInDataFolder = string.Equals(
                        sourcePath,
                        destinationPath,
                        StringComparison.OrdinalIgnoreCase);

                    if (!alreadyInDataFolder)
                    {
                        if (File.Exists(destinationPath))
                        {
                            throw new IOException(
                                "يوجد ملف بنفس الاسم داخل مجلد Data.");
                        }

                        File.Copy(filePath, destinationPath, false);

                        copiedFiles.Add(destinationPath);
                    }

                    knownDates.Add(fileDate);
                    result.ImportedFiles.Add(fileName);
                }
                catch (Exception ex)
                {
                    result.RejectedFiles.Add(
                        fileName + " — " + ex.Message);
                }
            }

            // إعادة تحميل الأرشيف المشترك بعد انتهاء المحاولات
            try
            {
                provider.LoadFolder(dataFolder);
            }
            catch
            {
                // حذف الملفات المنسوخة عند فشل العملية
                foreach (string copiedFile in copiedFiles)
                {
                    try
                    {
                        if (File.Exists(copiedFile))
                            File.Delete(copiedFile);
                    }
                    catch
                    {
                        // تجاهل خطأ الحذف
                    }
                }

                // إعادة بناء الأرشيف
                try
                {
                    provider.LoadFolder(dataFolder);
                }
                catch
                {
                    // الاحتفاظ برسالة الخطأ الأصلية
                }

                throw;
            }

            return result;
        }
    }
}
