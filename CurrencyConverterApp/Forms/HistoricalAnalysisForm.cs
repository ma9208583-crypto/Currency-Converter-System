using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using CurrencyConverterApp.Models;
using CurrencyConverterApp.Services;

namespace CurrencyConverterApp.Forms
{
    public partial class HistoricalAnalysisForm : BaseForm
    {
        private IExchangeRateProvider archiveService;
        private HistoricalAnalysisService historicalAnalysisService;

        public HistoricalAnalysisForm()
        {
            InitializeComponent();

            archiveService = new RateArchiveService();
            historicalAnalysisService = new HistoricalAnalysisService();

            LoadRatesArchive();
            SetupCurrencyComboBox();

            if (cmbCurrency.SelectedIndex != -1)
            {
                DisplayHistoricalChart();
            }
            else
            {
                ResetAnalysisDisplay();
            }
        }

        // تحميل أرشيف الأسعار
        private void LoadRatesArchive()
        {
            try
            {
                // تحديد مسار Data حسب بيئة التشغيل
                string startupFolder = Application.StartupPath;

                DirectoryInfo startupDirectory =
                    new DirectoryInfo(startupFolder);

                bool runningFromVisualStudio =
                    startupDirectory.Name.Equals(
                        "Debug", StringComparison.OrdinalIgnoreCase) ||
                    startupDirectory.Name.Equals(
                        "Release", StringComparison.OrdinalIgnoreCase);

                string dataFolder;

                if (runningFromVisualStudio &&
                    startupDirectory.Parent != null &&
                    startupDirectory.Parent.Name.Equals(
                        "bin", StringComparison.OrdinalIgnoreCase))
                {
                    dataFolder = Path.GetFullPath(
                        Path.Combine(startupFolder, @"..\..\Data"));
                }
                else
                {
                    dataFolder = Path.Combine(startupFolder, "Data");
                }

                archiveService.LoadFolder(dataFolder);

                var archive = archiveService.GetArchive();

                if (archive.Count == 0)
                {
                    MessageBox.Show(
                        "لا توجد ملفات أسعار في مجلد Data.",
                        "تنبيه",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return;
                }

                // السماح بالتنقل بين جميع تواريخ التقويم
                dtpFromDate.MinDate = DateTimePicker.MinimumDateTime;
                dtpFromDate.MaxDate = DateTimePicker.MaximumDateTime;

                dtpToDate.MinDate = DateTimePicker.MinimumDateTime;
                dtpToDate.MaxDate = DateTimePicker.MaximumDateTime;

                // تحديد أول وآخر تاريخ متوفر في الأرشيف
                dtpFromDate.Value = archive.Keys[0];
                dtpToDate.Value = archive.Keys[archive.Count - 1];
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "حدث خطأ أثناء تحميل أرشيف الأسعار:\n" + ex.Message,
                    "خطأ",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // إعداد قائمة العملات باستثناء الدولار الأمريكي
        private void SetupCurrencyComboBox()
        {
            cmbCurrency.Items.Clear();

            var archive = archiveService.GetArchive();

            HashSet<string> currencies = new HashSet<string>();

            foreach (var item in archive.Values)
            {
                foreach (string currencyCode in item.Rates.Keys)
                {
                    if (currencyCode != "USD")
                        currencies.Add(currencyCode);
                }
            }

            List<string> sortedCurrencies =
                new List<string>(currencies);

            sortedCurrencies.Sort();

            foreach (string currencyCode in sortedCurrencies)
            {
                cmbCurrency.Items.Add(currencyCode);
            }

            if (cmbCurrency.Items.Contains("ILS"))
                cmbCurrency.SelectedItem = "ILS";
            else if (cmbCurrency.Items.Count > 0)
                cmbCurrency.SelectedIndex = 0;
        }

        // تنفيذ التحليل عند الضغط على الزر
        private void btnShowChart_Click(object sender, EventArgs e)
        {
            if (cmbCurrency.SelectedIndex == -1)
            {
                MessageBox.Show(
                    "يرجى اختيار العملة.",
                    "تنبيه",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            if (dtpFromDate.Value.Date > dtpToDate.Value.Date)
            {
                MessageBox.Show(
                    "تاريخ البداية يجب أن يكون قبل تاريخ النهاية.",
                    "تنبيه",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            DisplayHistoricalChart();
        }

        // عرض الرسم البياني والإحصائيات
        private void DisplayHistoricalChart()
        {
            DateTime fromDate = dtpFromDate.Value.Date;
            DateTime toDate = dtpToDate.Value.Date;

            string currencyCode = cmbCurrency.SelectedItem.ToString();

            // إعادة ضبط النتائج السابقة
            ResetAnalysisDisplay();

            var archive = archiveService.GetArchive();

            // استخراج الأسعار المتوفرة خلال الفترة
            List<Tuple<DateTime, decimal>> history =
                historicalAnalysisService.GetCurrencyHistory(
                    archive,
                    currencyCode,
                    fromDate,
                    toDate);

            if (history.Count == 0)
            {
                MessageBox.Show(
                    "لا توجد أسعار لهذه العملة خلال الفترة المحددة.",
                    "تنبيه",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            // إعداد منطقة الرسم
            ChartArea chartArea = new ChartArea("HistoricalArea");

            chartArea.BackColor = Color.White;

            chartArea.AxisX.Title = "التاريخ";
            chartArea.AxisY.Title = "عدد وحدات العملة مقابل دولار واحد";

            chartArea.AxisX.Interval = 1;
            chartArea.AxisX.MajorGrid.Enabled = false;
            chartArea.AxisX.LabelStyle.Angle = -45;

            chartArea.AxisX.LineColor =
                Color.FromArgb(200, 200, 200);

            chartArea.AxisY.LineColor =
                Color.FromArgb(200, 200, 200);

            chartArea.AxisY.LabelStyle.Format = "N4";

            chartArea.AxisY.MajorGrid.LineColor =
                Color.FromArgb(230, 235, 240);

            // حساب نطاق المحور الرأسي تلقائياً
            decimal minRate =
                historicalAnalysisService.GetLowestRate(history);

            decimal maxRate =
                historicalAnalysisService.GetHighestRate(history);

            decimal range = maxRate - minRate;

            // تحديد فاصل مناسب للمحور
            decimal rawInterval = range / 7m;

            // معالجة حالة تساوي جميع الأسعار
            if (rawInterval <= 0)
                rawInterval = Math.Abs(minRate) * 0.01m;

            if (rawInterval <= 0)
                rawInterval = 0.0001m;

            decimal magnitude = (decimal)Math.Pow(
                10,
                Math.Floor(Math.Log10((double)rawInterval)));

            decimal normalizedInterval = rawInterval / magnitude;

            decimal niceInterval;

            if (normalizedInterval <= 1m)
                niceInterval = 1m;
            else if (normalizedInterval <= 2m)
                niceInterval = 2m;
            else if (normalizedInterval <= 5m)
                niceInterval = 5m;
            else
                niceInterval = 10m;

            decimal interval = niceInterval * magnitude;

            // حساب حدود المحور
            decimal axisMin =
                Math.Floor(minRate / interval) * interval;

            decimal axisMax =
                Math.Ceiling(maxRate / interval) * interval;

            // إضافة مساحة عند تساوي الحدود
            if (axisMax <= axisMin)
            {
                axisMin -= interval;
                axisMax += interval;
            }

            // تطبيق إعدادات المحور مع إضافة هامش علوي
            decimal topPadding = interval * 0.2m;

            chartArea.AxisY.Minimum = (double)axisMin;
            chartArea.AxisY.Maximum =
                (double)(axisMax + topPadding);

            chartArea.AxisY.Interval = (double)interval;
            chartArea.AxisY.IsStartedFromZero = false;
            chartArea.AxisY.LabelStyle.Format = "N4";

            chartHistorical.ChartAreas.Add(chartArea);

            // عنوان الرسم البياني في أعلى اليمين
            Title chartTitle = new Title(
                "\u200E1 USD → " + currencyCode + "\u200E",
                Docking.Top,
                new Font("Tahoma", 12, FontStyle.Bold),
                Color.FromArgb(30, 30, 36));

            chartTitle.Alignment = ContentAlignment.MiddleRight;

            chartHistorical.Titles.Add(chartTitle);

            // إعداد سلسلة الأسعار
            Series series = new Series("ExchangeRate");

            series.ChartArea = "HistoricalArea";
            series.ChartType = SeriesChartType.Line;
            series.BorderWidth = 3;
            series.Color = Color.FromArgb(0, 150, 136);

            series.IsVisibleInLegend = false;

            // إعداد النقاط الدائرية
            series.MarkerStyle = MarkerStyle.Circle;
            series.MarkerSize = 9;
            series.MarkerColor = Color.FromArgb(0, 150, 136);
            series.MarkerBorderColor = Color.White;
            series.MarkerBorderWidth = 1;

            // إعداد تسميات القيم
            series.IsValueShownAsLabel = true;
            series.LabelFormat = "N4";

            series.Font = new Font("Tahoma", 9, FontStyle.Bold);
            series.LabelForeColor = Color.FromArgb(30, 30, 36);

            series["LabelStyle"] = "Top";

            series.SmartLabelStyle.Enabled = false;

            // إضافة نقاط الأسعار إلى الرسم
            foreach (Tuple<DateTime, decimal> item in history)
            {
                int pointIndex = series.Points.AddXY(
                    item.Item1.ToString("dd/MM/yyyy"),
                    item.Item2);

                series.Points[pointIndex].Label =
                    item.Item2.ToString("N4");
            }

            chartHistorical.Series.Add(series);

            // تحديث الإحصائيات
            UpdateStatistics(history);
        }

        // تحديث بطاقات الإحصائيات
        private void UpdateStatistics(
            List<Tuple<DateTime, decimal>> history)
        {
            lblDaysValue.Text = history.Count.ToString();

            lblMinValue.Text =
                historicalAnalysisService
                .GetLowestRate(history)
                .ToString("N4");

            lblMaxValue.Text =
                historicalAnalysisService
                .GetHighestRate(history)
                .ToString("N4");

            lblAverageValue.Text =
                historicalAnalysisService
                .GetAverageRate(history)
                .ToString("N4");
        }

        // مسح الرسم والإحصائيات القديمة
        private void ResetAnalysisDisplay()
        {
            chartHistorical.Series.Clear();
            chartHistorical.ChartAreas.Clear();
            chartHistorical.Titles.Clear();

            chartHistorical.Legends.Clear();

            lblDaysValue.Text = "0";
            lblMinValue.Text = "0.0000";
            lblMaxValue.Text = "0.0000";
            lblAverageValue.Text = "0.0000";
        }

        private void HistoricalAnalysisForm_Load(
            object sender, EventArgs e)
        {
        }
    }
}
