using System;
using System.Collections.Generic;
using System.Windows.Forms;
using CurrencyConverterApp.Models;
using CurrencyConverterApp.Services;
using System.Data;

namespace CurrencyConverterApp.Forms
{
    public partial class FavoritesForm : BaseForm
    {
        private FavoritesService favoritesService;

        private DataTable favoritesTable;
        private BindingSource favoritesBindingSource;

    

        // حدث لإرسال زوج العملات إلى MainForm
        public event Action<string, string> UseFavoriteRequested;

        // المُنشئ الافتراضي للمصمم
        public FavoritesForm() : this(new FavoritesService())
        {
        }

        // المُنشئ الذي يستقبل خدمة المفضلة المشتركة
        public FavoritesForm(FavoritesService favoritesService)
        {
            InitializeComponent();

            SetupFavoritesTable();

            this.favoritesService =
                favoritesService ?? new FavoritesService();


            // ربط الأحداث
            btnUseFavorite.Click += btnUseFavorite_Click;
            btnDeleteFavorite.Click += btnDeleteFavorite_Click;

            dgvFavorites.SelectionChanged +=
                dgvFavorites_SelectionChanged;

            dgvFavorites.CellDoubleClick +=
                dgvFavorites_CellDoubleClick;

   

            Load += FavoritesForm_Load;
        }

        private void SetupFavoritesTable()
        {
            favoritesTable = new DataTable();

            favoritesTable.Columns.Add("FromCurrency", typeof(string));
            favoritesTable.Columns.Add("ToCurrency", typeof(string));

            favoritesBindingSource = new BindingSource();
            favoritesBindingSource.DataSource = favoritesTable;

            dgvFavorites.AutoGenerateColumns = false;

            dgvFavorites.Columns["colFromCurrency"].DataPropertyName =
                "FromCurrency";

            dgvFavorites.Columns["colToCurrency"].DataPropertyName =
                "ToCurrency";

            dgvFavorites.Columns["colFromCurrency"].SortMode =
                DataGridViewColumnSortMode.Automatic;

            dgvFavorites.Columns["colToCurrency"].SortMode =
                DataGridViewColumnSortMode.Automatic;

            dgvFavorites.DataSource = favoritesBindingSource;
        }

        // تحميل المفضلة عند فتح النافذة
        private void FavoritesForm_Load(object sender, EventArgs e)
        {
            RefreshFavoritesGrid();
        }

        // تحديث جدول العملات المفضلة
        private void RefreshFavoritesGrid()
        {
            List<FavoritePair> favorites =
                favoritesService.GetFavorites();

            favoritesTable.Rows.Clear();

            foreach (FavoritePair favorite in favorites)
            {
                favoritesTable.Rows.Add(
                    favorite.FromCurrency,
                    favorite.ToCurrency);
            }

            bool hasFavorites = favorites.Count > 0;

            lblEmptyFavorites.Visible = !hasFavorites;

            UpdateSelectionButtons();
        }

        // الحصول على زوج العملات المحدد
        private FavoritePair GetSelectedFavorite()
        {
            if (dgvFavorites.CurrentRow == null)
                return null;

            DataRowView row =
                dgvFavorites.CurrentRow.DataBoundItem as DataRowView;

            if (row == null)
                return null;

            string fromCurrency =
                row["FromCurrency"].ToString();

            string toCurrency =
                row["ToCurrency"].ToString();

            return new FavoritePair(fromCurrency, toCurrency);
        }

        // تحديث حالة الأزرار حسب الصف المحدد
        private void UpdateSelectionButtons()
        {
            bool selected = GetSelectedFavorite() != null;

            btnUseFavorite.Enabled = selected;
            btnDeleteFavorite.Enabled = selected;
        }

        // عند تغيير الصف المحدد
        private void dgvFavorites_SelectionChanged(
            object sender, EventArgs e)
        {
            UpdateSelectionButtons();
        }

        // استخدام زوج العملات المحدد
        private void btnUseFavorite_Click(
            object sender, EventArgs e)
        {
            FavoritePair selected = GetSelectedFavorite();

            if (selected == null)
                return;

            UseFavoriteRequested?.Invoke(
                selected.FromCurrency,
                selected.ToCurrency);
        }

        // حذف زوج العملات المحدد
        private void btnDeleteFavorite_Click(
            object sender, EventArgs e)
        {
            FavoritePair selected = GetSelectedFavorite();

            if (selected == null)
                return;

            favoritesService.RemoveFavorite(
                selected.FromCurrency,
                selected.ToCurrency);

            RefreshFavoritesGrid();
        }

        // استخدام الزوج عند الضغط مرتين على الصف
        private void dgvFavorites_CellDoubleClick(
            object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            btnUseFavorite_Click(sender, EventArgs.Empty);
        }

       
    }
}
