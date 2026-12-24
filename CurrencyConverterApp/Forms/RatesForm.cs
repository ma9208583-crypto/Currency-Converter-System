using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using System.Globalization;
using CurrencyConverterApp.Models;
using CurrencyConverterApp.Services;

namespace CurrencyConverterApp.Forms
{
    public partial class RatesForm : BaseForm
    {
        private IExchangeRateProvider archiveService;
        private IFileStorage fileStorage;
        private Dictionary<string, string> currencyNames;
        private string dataFolder;

        public RatesForm()
        {
            InitializeComponent();

            dataFolder = Path.GetFullPath(
            Path.Combine(Application.StartupPath, @"..\..\Data"));

            archiveService = new RateArchiveService();
            fileStorage = new JsonFileService();

            currencyNames = new Dictionary<string, string>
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

            SetupRatesGrid();

            cmbRatesDate.SelectedIndexChanged +=
                (s, e) => DisplaySelectedRates();

            LoadRatesArchive();
        }

        private void SetupRatesGrid()
        {
            dgvRates.Columns.Clear();
            dgvRates.AutoGenerateColumns = false;

            dgvRates.Columns.Add("colCode", "رمز العملة");
            dgvRates.Columns.Add("colCurrencyName", "اسم العملة");
            dgvRates.Columns.Add("colRate", "لكل دولار");

            dgvRates.Columns["colCode"].FillWeight = 25;
            dgvRates.Columns["colCurrencyName"].FillWeight = 45;
            dgvRates.Columns["colRate"].FillWeight = 30;

            dgvRates.Columns["colRate"].DefaultCellStyle.Format = "N4";

            dgvRates.ColumnHeadersDefaultCellStyle.Font =
                new Font("Tahoma", 11, FontStyle.Bold);

            dgvRates.ColumnHeadersDefaultCellStyle.BackColor =
                Color.FromArgb(30, 30, 36);

            dgvRates.ColumnHeadersDefaultCellStyle.ForeColor =
                Color.White;

            dgvRates.EnableHeadersVisualStyles = false;
        }

        private void LoadRatesArchive()
        {
            try
            {
                Directory.CreateDirectory(dataFolder);

                archiveService.LoadFolder(dataFolder);

                RefreshRatesDates();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "حدث خطأ أثناء تحميل ملفات الأسعار:\n" + ex.Message,
                    "خطأ",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void RefreshRatesDates()
        {
            cmbRatesDate.Items.Clear();

            foreach (KeyValuePair<DateTime, ExchangeRateData> item
                in archiveService.GetArchive())
            {
                cmbRatesDate.Items.Add(
                    item.Key.ToString("dd-MM-yyyy"));
            }

            if (cmbRatesDate.Items.Count > 0)
            {
                cmbRatesDate.SelectedIndex =
                    cmbRatesDate.Items.Count - 1;
            }
            else
            {
                dgvRates.Rows.Clear();

                lblRatesSummary.Text =
                    "لا توجد بيانات أسعار متاحة.";
            }
        }

        private void DisplaySelectedRates()
        {
            if (cmbRatesDate.SelectedIndex == -1)
                return;

            DateTime selectedDate = DateTime.ParseExact(
                cmbRatesDate.SelectedItem.ToString(),
                "dd-MM-yyyy",
                CultureInfo.InvariantCulture);

            ExchangeRateData selectedData = null;

            foreach (KeyValuePair<DateTime, ExchangeRateData> item
                in archiveService.GetArchive())
            {
                if (item.Key.Date == selectedDate.Date)
                {
                    selectedData = item.Value;
                    break;
                }
            }

            if (selectedData == null)
                return;

            dgvRates.Rows.Clear();

            foreach (KeyValuePair<string, decimal> rate
                in selectedData.Rates)
            {
                string currencyName;

                if (!currencyNames.TryGetValue(
                    rate.Key, out currencyName))
                {
                    currencyName = rate.Key;
                }

                dgvRates.Rows.Add(
                    rate.Key,
                    currencyName,
                    rate.Value);
            }

            lblRatesSummary.Text =
                "تاريخ الأسعار: " +
                selectedDate.ToString("dd-MM-yyyy") +
                " | عدد العملات: " +
                selectedData.Rates.Count;
        }

        private void btnImportJson_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();

            openFileDialog.Title = "اختر ملفات أسعار العملات";
            openFileDialog.Filter = "JSON Files (*.json)|*.json";
            openFileDialog.Multiselect = true;

            if (openFileDialog.ShowDialog() != DialogResult.OK)
                return;

            List<string> filesToCopy = new List<string>();
            List<string> copiedFiles = new List<string>();
            List<DateTime> importedDates = new List<DateTime>();

            try
            {
                Directory.CreateDirectory(dataFolder);

                foreach (KeyValuePair<DateTime, ExchangeRateData> item
                    in archiveService.GetArchive())
                {
                    importedDates.Add(item.Key.Date);
                }

                // المرحلة الأولى: التحقق من جميع الملفات
                foreach (string filePath in openFileDialog.FileNames)
                {
                    ExchangeRateData data =
                        fileStorage.ReadExchangeRateFile(filePath);

                    DateTime fileDate = data.Date.Date;

                    if (importedDates.Contains(fileDate))
                    {
                        throw new Exception(
                            "يوجد ملف في الأرشيف بتاريخ " +
                            fileDate.ToString("dd-MM-yyyy") +
                            " ولا يمكن استيراد تاريخ مكرر.");
                    }

                    importedDates.Add(fileDate);

                    string sourcePath = Path.GetFullPath(filePath);

                    string destinationPath = Path.GetFullPath(
                        Path.Combine(
                            dataFolder,
                            Path.GetFileName(filePath)));

                    if (!string.Equals(
                        sourcePath,
                        destinationPath,
                        StringComparison.OrdinalIgnoreCase))
                    {
                        if (File.Exists(destinationPath))
                        {
                            throw new Exception(
                                "يوجد ملف بنفس الاسم داخل مجلد Data:\n" +
                                Path.GetFileName(filePath));
                        }

                        filesToCopy.Add(filePath);
                    }
                }

                // المرحلة الثانية: نسخ الملفات
                foreach (string filePath in filesToCopy)
                {
                    string destinationPath = Path.Combine(
                        dataFolder,
                        Path.GetFileName(filePath));

                    File.Copy(filePath, destinationPath, false);

                    copiedFiles.Add(destinationPath);
                }

                // المرحلة الثالثة: إعادة تحميل الأرشيف
                archiveService = new RateArchiveService();

                archiveService.LoadFolder(dataFolder);

                RefreshRatesDates();

                MessageBox.Show(
                    "تم استيراد " +
                    openFileDialog.FileNames.Length +
                    " ملف JSON بنجاح.",
                    "نجاح الاستيراد",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.None);
            }
            catch (Exception ex)
            {
                // حذف الملفات المنسوخة عند فشل العملية
                foreach (string filePath in copiedFiles)
                {
                    try
                    {
                        if (File.Exists(filePath))
                            File.Delete(filePath);
                    }
                    catch
                    {
                        // تجاهل خطأ الحذف
                    }
                }

                // إعادة بناء الأرشيف من الملفات الموجودة
                try
                {
                    archiveService = new RateArchiveService();

                    archiveService.LoadFolder(dataFolder);

                    RefreshRatesDates();
                }
                catch
                {
                    // الاحتفاظ برسالة الخطأ الأصلية
                }

                MessageBox.Show(
                    "تعذر استيراد الملفات:\n" + ex.Message,
                    "خطأ في الاستيراد",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}
