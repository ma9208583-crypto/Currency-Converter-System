using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Windows.Forms;
using CurrencyConverterApp.Models;
using CurrencyConverterApp.Services;

namespace CurrencyConverterApp.Forms
{
    public partial class ConverterForm : BaseForm
    {
        private IExchangeRateProvider archiveService;
        private CurrencyConverterService converterService;
        private FavoritesService favoritesService;

        private ExchangeRateData latestRates;
        private Dictionary<string, string> currencyNames;

        private bool isLoadingCurrencies = false;
        private bool isUpdatingSelection = false;

        // رموز العملات المطلوبة عند فتح النافذة من المفضلة
        private string initialFromCurrency;
        private string initialToCurrency;

        // المُنشئ الافتراضي للمصمم
        public ConverterForm()
            : this(new FavoritesService(), null, null)
        {
        }

        // المُنشئ الذي يستقبل خدمة المفضلة المشتركة
        public ConverterForm(FavoritesService favoritesService)
            : this(favoritesService, null, null)
        {
        }

        // المُنشئ الذي يستقبل زوج العملات من المفضلة
        public ConverterForm(
            FavoritesService favoritesService,
            string fromCurrency,
            string toCurrency)
        {
            InitializeComponent();

            archiveService = new RateArchiveService();
            converterService = new CurrencyConverterService();

            this.favoritesService =
                favoritesService ?? new FavoritesService();

            initialFromCurrency = fromCurrency;
            initialToCurrency = toCurrency;

            // ربط أحداث تغيير العملات
            cmbFromCurrency.SelectedIndexChanged += CurrencySelectionChanged;
            cmbToCurrency.SelectedIndexChanged += CurrencySelectionChanged;
        }

        // تحميل العملات عند فتح النافذة
        private void ConverterForm_Load(object sender, EventArgs e)
        {
            LoadCurrencies();
        }

        // تحميل أحدث أسعار العملات وتاريخ آخر سجل
        private void LoadCurrencies()
        {
            try
            {
                isLoadingCurrencies = true;

                // إعادة تهيئة البيانات القديمة
                latestRates = null;

                cmbFromCurrency.Items.Clear();
                cmbToCurrency.Items.Clear();

                txtResult.Clear();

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

                // إنشاء خدمة جديدة لضمان قراءة الملفات من جديد
                archiveService = new RateArchiveService();

                archiveService.LoadFolder(dataFolder);

                // الحصول على أحدث سجل حسب التاريخ
                latestRates = archiveService.GetLatestRates();

                // التحقق من توفر بيانات الأسعار
                if (latestRates == null ||
                    latestRates.Rates == null ||
                    latestRates.Rates.Count == 0)
                {
                    lblLatestDate.Text =
                        "لا توجد بيانات أسعار متاحة.";

                    lblConversionMessage.Text =
                        "لا توجد أسعار عملات متاحة.";

                    return;
                }

                // عرض تاريخ أحدث سجل
                lblLatestDate.Text =
                    latestRates.Date.ToString("yyyy-MM-dd");

                // أسماء العملات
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

                // تحميل العملات من أحدث سجل
                foreach (KeyValuePair<string, decimal> rate
                    in latestRates.Rates)
                {
                    string currencyName;

                    if (!currencyNames.TryGetValue(
                        rate.Key, out currencyName))
                    {
                        currencyName = rate.Key;
                    }

                    string currencyItem =
                        rate.Key + " - " + currencyName;

                    cmbFromCurrency.Items.Add(currencyItem);
                    cmbToCurrency.Items.Add(currencyItem);
                }

                // تحديد العملات الافتراضية
                if (cmbFromCurrency.Items.Count > 0)
                    cmbFromCurrency.SelectedIndex = 0;

                if (cmbToCurrency.Items.Count > 1)
                    cmbToCurrency.SelectedIndex = 1;

                // اختيار العملات القادمة من المفضلة
                if (!string.IsNullOrWhiteSpace(initialFromCurrency))
                {
                    SelectCurrencyByCode(
                        cmbFromCurrency,
                        initialFromCurrency);
                }

                if (!string.IsNullOrWhiteSpace(initialToCurrency))
                {
                    SelectCurrencyByCode(
                        cmbToCurrency,
                        initialToCurrency);
                }
            }
            catch (Exception ex)
            {
                latestRates = null;

                cmbFromCurrency.Items.Clear();
                cmbToCurrency.Items.Clear();

                txtResult.Clear();

                lblLatestDate.Text =
                    "تعذر تحميل بيانات الأسعار.";

                lblConversionMessage.Text =
                    "تعذر تحميل أسعار العملات.";

                MessageBox.Show(
                    "حدث خطأ أثناء تحميل أسعار العملات:\n" + ex.Message,
                    "خطأ",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                isLoadingCurrencies = false;

                // تحديث التحويل فقط عند توفر بيانات صالحة
                if (latestRates != null &&
                    latestRates.Rates != null &&
                    latestRates.Rates.Count > 0 &&
                    cmbFromCurrency.SelectedIndex != -1 &&
                    cmbToCurrency.SelectedIndex != -1)
                {
                    RefreshConversionDisplay();
                }
            }
        }

        // تحديد العملة باستخدام رمزها
        private bool SelectCurrencyByCode(
            ComboBox comboBox,
            string currencyCode)
        {
            for (int i = 0; i < comboBox.Items.Count; i++)
            {
                string item = comboBox.Items[i].ToString();

                string code = item.Split('-')[0].Trim();

                if (code.Equals(
                    currencyCode,
                    StringComparison.OrdinalIgnoreCase))
                {
                    comboBox.SelectedIndex = i;
                    return true;
                }
            }

            return false;
        }

        // استخراج رمز العملة المحددة
        private string GetCurrencyCode(ComboBox comboBox)
        {
            return comboBox.SelectedItem
                .ToString().Split('-')[0].Trim();
        }

        // عند تغيير أي من العملتين
        private void CurrencySelectionChanged(
            object sender, EventArgs e)
        {
            if (isLoadingCurrencies || isUpdatingSelection)
                return;

            RefreshConversionDisplay();
        }

        // تحديث سعر الصرف ونتيجة التحويل تلقائياً
        private void RefreshConversionDisplay()
        {
            try
            {
                // التحقق من توفر أسعار العملات واختيار العملتين
                if (latestRates == null ||
                    latestRates.Rates == null ||
                    cmbFromCurrency.SelectedIndex == -1 ||
                    cmbToCurrency.SelectedIndex == -1)
                {
                    txtResult.Clear();

                    lblConversionMessage.Text =
                        "يرجى اختيار عملتي التحويل والتأكد من توفر الأسعار.";

                    return;
                }

                // التحقق من أن حقل المبلغ غير فارغ
                if (string.IsNullOrWhiteSpace(txtAmount.Text))
                {
                    txtResult.Clear();

                    lblConversionMessage.Text =
                        "يرجى إدخال المبلغ المراد تحويله.";

                    return;
                }

                decimal amount;

                // التحقق من صحة المبلغ وأنه رقم
                if (!decimal.TryParse(
                    txtAmount.Text.Trim(),
                    NumberStyles.Number,
                    CultureInfo.CurrentCulture,
                    out amount))
                {
                    txtResult.Clear();

                    lblConversionMessage.Text =
                        "يرجى إدخال مبلغ رقمي صحيح.";

                    return;
                }

                // التحقق من أن المبلغ غير سالب
                if (amount < 0)
                {
                    txtResult.Clear();

                    lblConversionMessage.Text =
                        "يجب أن يكون المبلغ صفرًا أو أكبر.";

                    return;
                }

                string fromCode =
                    GetCurrencyCode(cmbFromCurrency);

                string toCode =
                    GetCurrencyCode(cmbToCurrency);

                // التحقق من اختيار العملة نفسها
                if (fromCode == toCode)
                {
                    txtResult.Clear();

                    lblConversionMessage.Text =
                        "يرجى اختيار عملتين مختلفتين لإتمام التحويل.";

                    return;
                }

                // الحصول على أسعار العملات
                decimal fromRate = latestRates.Rates[fromCode];
                decimal toRate = latestRates.Rates[toCode];

                // التحقق من صلاحية أسعار العملات
                if (fromRate <= 0 || toRate <= 0)
                {
                    txtResult.Clear();

                    lblConversionMessage.Text =
                        "أسعار العملات غير صالحة لإتمام عملية التحويل.";

                    return;
                }

                // حساب سعر الصرف
                decimal exchangeRate = toRate / fromRate;

                // عرض سعر تحويل وحدة واحدة
                lblConversionMessage.Text =
                    "سعر التحويل: " +
                    "\u200E1 " + fromCode +
                    " = " + exchangeRate.ToString("N4") +
                    " " + toCode + "\u200E";

                // تنفيذ التحويل تلقائياً
                decimal result = converterService.ConvertCurrency(
                    amount,
                    fromRate,
                    toRate);

                // عرض الناتج مع رمز العملة المستهدفة
                txtResult.Text =
                    "\u200E" + result.ToString("N4") +
                    " " + toCode + "\u200E";
            }
            catch (Exception ex)
            {
                txtResult.Clear();

                lblConversionMessage.Text =
                    "تعذر إتمام التحويل: " + ex.Message;
            }
        }

        // زر التحويل
        private void btnConvert_Click(object sender, EventArgs e)
        {
            RefreshConversionDisplay();
        }

        // تبديل العملتين
        private void btnSwapCurrencies_Click(
            object sender, EventArgs e)
        {
            int fromIndex = cmbFromCurrency.SelectedIndex;
            int toIndex = cmbToCurrency.SelectedIndex;

            if (fromIndex == -1 || toIndex == -1)
                return;

            isUpdatingSelection = true;

            cmbFromCurrency.SelectedIndex = toIndex;
            cmbToCurrency.SelectedIndex = fromIndex;

            isUpdatingSelection = false;

            // تحديث السعر والنتيجة بعد التبديل
            RefreshConversionDisplay();
        }

        // إضافة العملات إلى المفضلة
        private void btnAddFavorite_Click(
            object sender, EventArgs e)
        {
            if (cmbFromCurrency.SelectedIndex == -1 ||
                cmbToCurrency.SelectedIndex == -1)
            {
                MessageBox.Show(
                    "يرجى اختيار العملتين أولاً.",
                    "تنبيه",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.None);

                return;
            }

            string fromCode =
                GetCurrencyCode(cmbFromCurrency);

            string toCode =
                GetCurrencyCode(cmbToCurrency);

            if (fromCode == toCode)
            {
                MessageBox.Show(
                    "لا يمكن إضافة العملة نفسها مرتين.",
                    "تنبيه",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.None);

                return;
            }

            bool added = favoritesService.AddFavorite(
                fromCode, toCode);

            if (added)
            {
                MessageBox.Show(
                    "تمت إضافة العملات إلى المفضلة بنجاح.",
                    "المفضلة",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.None);
            }
            else
            {
                MessageBox.Show(
                    "زوج العملات موجود في المفضلة مسبقاً.",
                    "المفضلة",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.None);
            }
        }

        // تحديث نتيجة التحويل عند إدخال المبلغ أو مسحه
        private void txtAmount_TextChanged(
            object sender, EventArgs e)
        {
            RefreshConversionDisplay();
        }
    }
}
