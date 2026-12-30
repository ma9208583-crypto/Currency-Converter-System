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
        private RateImportService importService;
        private string dataFolder;

        // منع تكرار رسالة التحذير خلال تشغيل البرنامج
        private static bool loadWarningShown = false;

        // المُنشئ الافتراضي للمصمم
        public RatesForm()
            : this(null)
        {
        }

        // المُنشئ الذي يستقبل مزود الأسعار المشترك
        public RatesForm(IExchangeRateProvider rateProvider)
        {
            InitializeComponent();

            // عرض الأرشيف بعد ظهور النافذة
            this.Shown += (s, e) =>
                BeginInvoke(new Action(LoadRatesArchive));

            dataFolder = AppDataHelper.GetDataFolder();

            archiveService = rateProvider ??
                AppDataHelper.CreateLoadedRateProvider();

            importService = new RateImportService();

            SetupRatesGrid();

            cmbRatesDate.SelectedIndexChanged +=
                (s, e) => DisplaySelectedRates();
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
                // الأرشيف محمّل مسبقاً في مزود الأسعار المشترك
                RefreshRatesDates();

                ShowLoadErrors();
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

        private void ShowLoadErrors()
        {
            if (loadWarningShown ||
                archiveService.LoadErrors.Count == 0)
                return;

            // تسجيل ظهور التحذير لمنع تكراره
            loadWarningShown = true;

            string message =
                "تعذّر تحميل بعض ملفات الأسعار:\n\n" +
                string.Join("\n", archiveService.LoadErrors);

            MessageBox.Show(
                message,
                "تحذير تحميل الأسعار",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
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
                string currencyName =
                    AppDataHelper.GetCurrencyName(rate.Key);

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
            string[] selectedFiles;

            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Title = "اختر ملفات أسعار العملات";
                openFileDialog.Filter = "JSON Files (*.json)|*.json";
                openFileDialog.Multiselect = true;

                if (openFileDialog.ShowDialog() != DialogResult.OK)
                    return;

                selectedFiles = openFileDialog.FileNames;
            }

            try
            {
                // استيراد الملفات وتحديث الأرشيف المشترك
                ImportResult result = importService.ImportFiles(
                    selectedFiles,
                    dataFolder,
                    archiveService);

                RefreshRatesDates();

                ShowImportResult(result, selectedFiles.Length);
            }
            catch (Exception ex)
            {
                try
                {
                    RefreshRatesDates();
                }
                catch
                {
                    // الاحتفاظ برسالة الخطأ الأصلية
                }

                MessageBox.Show(
                    "حدث خطأ أثناء عملية الاستيراد:\n" + ex.Message,
                    "خطأ في الاستيراد",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // عرض نتيجة الاستيراد لملف واحد أو عدة ملفات
        private void ShowImportResult(
            ImportResult result, int selectedCount)
        {
            // عند اختيار ملف واحد
            if (selectedCount == 1)
            {
                if (result.RejectedFiles.Count > 0)
                {
                    MessageBox.Show(
                        "تعذر استيراد الملفات:\n" +
                        result.RejectedFiles[0],
                        "خطأ في الاستيراد",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
                else
                {
                    MessageBox.Show(
                        "تم استيراد 1 ملف JSON بنجاح.",
                        "نجاح الاستيراد",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.None);
                }

                return;
            }

            // عند اختيار أكثر من ملف
            string message =
                "تم استيراد " +
                result.ImportedFiles.Count +
                " ملف بنجاح.";

            if (result.RejectedFiles.Count > 0)
            {
                message +=
                    "\n\nتعذّر استيراد " +
                    result.RejectedFiles.Count +
                    " ملف:\n\n" +
                    string.Join("\n", result.RejectedFiles);
            }

            MessageBox.Show(
                message,
                "نتيجة الاستيراد",
                MessageBoxButtons.OK,
                result.RejectedFiles.Count > 0
                    ? MessageBoxIcon.Warning
                    : MessageBoxIcon.None);
        }
    }
}
