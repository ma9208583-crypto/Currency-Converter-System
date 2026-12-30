using System;
using System.Windows.Forms;
using CurrencyConverterApp.Models;
using CurrencyConverterApp.Services;

namespace CurrencyConverterApp.Forms
{
    public partial class MainForm : BaseForm
    {
        private bool isSidebarCollapsed = false;
        private int sidebarExpandedWidth;

        private Form activeChildForm;

        // خدمة المفضلة المشتركة
        private FavoritesService favoritesService;

        // مزود الأسعار المشترك بين جميع النوافذ
        private IExchangeRateProvider rateProvider;

        public MainForm()
        {
            InitializeComponent();

            // حفظ العرض الأصلي للقائمة الجانبية
            sidebarExpandedWidth = pnlSidebar.Width;

            favoritesService = new FavoritesService();

            rateProvider = new RateArchiveService();

            LoadSharedArchive();

            // جعل البطاقات قابلة للضغط بالكامل
            MakeCardClickable(pnlRatesCard, () =>
                OpenChildForm(new RatesForm(rateProvider)));

            MakeCardClickable(pnlConverterCard, () =>
                OpenChildForm(new ConverterForm(favoritesService, rateProvider)));

            MakeCardClickable(pnlFavoritesCard, () =>
                OpenFavoritesPage());

            MakeCardClickable(pnlHistoryCard, () =>
                OpenChildForm(new HistoricalAnalysisForm(rateProvider)));

            // أزرار القائمة الجانبية
            btnHome.Click += (s, e) => ShowHome();

            btnRates.Click += (s, e) =>
                OpenChildForm(new RatesForm(rateProvider));

            btnConverter.Click += (s, e) =>
                OpenChildForm(new ConverterForm(favoritesService, rateProvider));

            btnFavorites.Click += (s, e) =>
                OpenFavoritesPage();

            btnHistory.Click += (s, e) =>
                OpenChildForm(new HistoricalAnalysisForm(rateProvider));

            btnLogout.Click += (s, e) =>
            {
                favoritesService.ClearFavorites();
                this.Close();
            };
        }

        // قراءة ملفات الأسعار مرة واحدة عند فتح النافذة الرئيسية
        private void LoadSharedArchive()
        {
            try
            {
                AppDataHelper.LoadArchive(rateProvider);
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

        // طي وفتح القائمة الجانبية
        private void btnToggleMenu_Click(object sender, EventArgs e)
        {
            if (isSidebarCollapsed)
            {
                pnlSidebar.Width = sidebarExpandedWidth;
                isSidebarCollapsed = false;

                // إظهار النصوص مع الرموز
                btnToggleMenu.Text = "☰  القائمة";
                btnHome.Text = "⌂  الرئيسية";
                btnRates.Text = "▤  أسعار العملات";
                btnConverter.Text = "⇄  تحويل العملات";
                btnFavorites.Text = "★  المفضلة";
                btnHistory.Text = "▥  التحليل التاريخي";
                btnLogout.Text = "↪  تسجيل الخروج";
            }
            else
            {
                pnlSidebar.Width = 60;
                isSidebarCollapsed = true;

                // إظهار الرموز فقط
                btnToggleMenu.Text = "☰";
                btnHome.Text = "⌂";
                btnRates.Text = "▤";
                btnConverter.Text = "⇄";
                btnFavorites.Text = "★";
                btnHistory.Text = "▥";
                btnLogout.Text = "↪";
            }
        }

        // جعل جميع عناصر البطاقة قابلة للضغط
        private void MakeCardClickable(Control control, Action action)
        {
            control.Cursor = Cursors.Hand;
            control.Click += (s, e) => action();

            foreach (Control child in control.Controls)
            {
                MakeCardClickable(child, action);
            }
        }

        // فتح صفحة المفضلة وربطها بنافذة التحويل
        private void OpenFavoritesPage()
        {
            FavoritesForm form =
                new FavoritesForm(favoritesService);

            form.UseFavoriteRequested += (from, to) =>
            {
                OpenChildForm(
                    new ConverterForm(
                        favoritesService, rateProvider, from, to));
            };

            OpenChildForm(form);
        }

        // فتح الصفحة داخل مساحة المحتوى
        private void OpenChildForm(Form childForm)
        {
            if (activeChildForm != null)
            {
                activeChildForm.Close();
                activeChildForm.Dispose();
            }

            pnlHome.Visible = false;

            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.Fill;

            pnlContent.Controls.Add(childForm);
            activeChildForm = childForm;

            childForm.Show();
            childForm.BringToFront();
        }

        // العودة إلى الصفحة الرئيسية
        private void ShowHome()
        {
            if (activeChildForm != null)
            {
                activeChildForm.Close();
                activeChildForm.Dispose();
                activeChildForm = null;
            }

            pnlHome.Visible = true;
            pnlHome.BringToFront();
        }
    }
}
