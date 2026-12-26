namespace CurrencyConverterApp.Forms
{
    partial class FavoritesForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            this.lblFavoritesTitle = new System.Windows.Forms.Label();
            this.btnUseFavorite = new System.Windows.Forms.Button();
            this.btnDeleteFavorite = new System.Windows.Forms.Button();
            this.dgvFavorites = new System.Windows.Forms.DataGridView();
            this.colFromCurrency = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colToCurrency = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pnlFavoriteActions = new System.Windows.Forms.Panel();
            this.lblEmptyFavorites = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvFavorites)).BeginInit();
            this.pnlFavoriteActions.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblFavoritesTitle
            // 
            this.lblFavoritesTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblFavoritesTitle.Font = new System.Drawing.Font("Tahoma", 20F, System.Drawing.FontStyle.Bold);
            this.lblFavoritesTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(36)))));
            this.lblFavoritesTitle.Location = new System.Drawing.Point(0, 0);
            this.lblFavoritesTitle.Name = "lblFavoritesTitle";
            this.lblFavoritesTitle.Size = new System.Drawing.Size(1000, 56);
            this.lblFavoritesTitle.TabIndex = 2;
            this.lblFavoritesTitle.Text = "التحويلات المفضلة";
            this.lblFavoritesTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // btnUseFavorite
            // 
            this.btnUseFavorite.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(150)))), ((int)(((byte)(136)))));
            this.btnUseFavorite.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnUseFavorite.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUseFavorite.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Bold);
            this.btnUseFavorite.ForeColor = System.Drawing.Color.White;
            this.btnUseFavorite.Location = new System.Drawing.Point(874, 17);
            this.btnUseFavorite.Name = "btnUseFavorite";
            this.btnUseFavorite.Size = new System.Drawing.Size(187, 49);
            this.btnUseFavorite.TabIndex = 4;
            this.btnUseFavorite.Text = " ⇄ استخدام الزوج";
            this.btnUseFavorite.UseVisualStyleBackColor = false;
            // 
            // btnDeleteFavorite
            // 
            this.btnDeleteFavorite.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(53)))), ((int)(((byte)(69)))));
            this.btnDeleteFavorite.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDeleteFavorite.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDeleteFavorite.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Bold);
            this.btnDeleteFavorite.ForeColor = System.Drawing.Color.White;
            this.btnDeleteFavorite.Location = new System.Drawing.Point(681, 17);
            this.btnDeleteFavorite.Name = "btnDeleteFavorite";
            this.btnDeleteFavorite.Size = new System.Drawing.Size(187, 49);
            this.btnDeleteFavorite.TabIndex = 4;
            this.btnDeleteFavorite.Text = " 🗑️ حذف المحدد";
            this.btnDeleteFavorite.UseVisualStyleBackColor = false;
            // 
            // dgvFavorites
            // 
            this.dgvFavorites.AllowUserToAddRows = false;
            this.dgvFavorites.AllowUserToDeleteRows = false;
            this.dgvFavorites.AllowUserToResizeColumns = false;
            this.dgvFavorites.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvFavorites.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            this.dgvFavorites.BackgroundColor = System.Drawing.Color.White;
            this.dgvFavorites.BorderStyle = System.Windows.Forms.BorderStyle.None;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(36)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Tahoma", 11F);
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvFavorites.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvFavorites.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvFavorites.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colFromCurrency,
            this.colToCurrency});
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle4.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Tahoma", 11F);
            dataGridViewCellStyle4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(36)))));
            dataGridViewCellStyle4.Padding = new System.Windows.Forms.Padding(5);
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(230)))), ((int)(((byte)(241)))));
            dataGridViewCellStyle4.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(36)))));
            dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvFavorites.DefaultCellStyle = dataGridViewCellStyle4;
            this.dgvFavorites.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvFavorites.EnableHeadersVisualStyles = false;
            this.dgvFavorites.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(209)))), ((int)(((byte)(213)))), ((int)(((byte)(219)))));
            this.dgvFavorites.Location = new System.Drawing.Point(0, 140);
            this.dgvFavorites.MultiSelect = false;
            this.dgvFavorites.Name = "dgvFavorites";
            this.dgvFavorites.ReadOnly = true;
            this.dgvFavorites.RowHeadersVisible = false;
            this.dgvFavorites.RowTemplate.Height = 40;
            this.dgvFavorites.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.dgvFavorites.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvFavorites.Size = new System.Drawing.Size(1000, 510);
            this.dgvFavorites.TabIndex = 5;
            this.dgvFavorites.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvFavorites_CellDoubleClick);
            // 
            // colFromCurrency
            // 
            this.colFromCurrency.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colFromCurrency.DataPropertyName = "FromCurrency";
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.colFromCurrency.DefaultCellStyle = dataGridViewCellStyle2;
            this.colFromCurrency.FillWeight = 50F;
            this.colFromCurrency.HeaderText = "من عملة";
            this.colFromCurrency.MinimumWidth = 100;
            this.colFromCurrency.Name = "colFromCurrency";
            this.colFromCurrency.ReadOnly = true;
            this.colFromCurrency.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colToCurrency
            // 
            this.colToCurrency.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colToCurrency.DataPropertyName = "ToCurrency";
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.colToCurrency.DefaultCellStyle = dataGridViewCellStyle3;
            this.colToCurrency.FillWeight = 50F;
            this.colToCurrency.HeaderText = "إلى عملة";
            this.colToCurrency.MinimumWidth = 100;
            this.colToCurrency.Name = "colToCurrency";
            this.colToCurrency.ReadOnly = true;
            this.colToCurrency.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // pnlFavoriteActions
            // 
            this.pnlFavoriteActions.Controls.Add(this.btnUseFavorite);
            this.pnlFavoriteActions.Controls.Add(this.btnDeleteFavorite);
            this.pnlFavoriteActions.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlFavoriteActions.Location = new System.Drawing.Point(0, 56);
            this.pnlFavoriteActions.Name = "pnlFavoriteActions";
            this.pnlFavoriteActions.Size = new System.Drawing.Size(1000, 84);
            this.pnlFavoriteActions.TabIndex = 6;
            // 
            // lblEmptyFavorites
            // 
            this.lblEmptyFavorites.AutoSize = true;
            this.lblEmptyFavorites.BackColor = System.Drawing.Color.Transparent;
            this.lblEmptyFavorites.Font = new System.Drawing.Font("Tahoma", 14F, System.Drawing.FontStyle.Bold);
            this.lblEmptyFavorites.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(119)))), ((int)(((byte)(119)))), ((int)(((byte)(119)))));
            this.lblEmptyFavorites.Location = new System.Drawing.Point(383, 300);
            this.lblEmptyFavorites.Name = "lblEmptyFavorites";
            this.lblEmptyFavorites.Size = new System.Drawing.Size(301, 23);
            this.lblEmptyFavorites.TabIndex = 7;
            this.lblEmptyFavorites.Text = "لا توجد تحويلات مفضلة حتى الآن";
            this.lblEmptyFavorites.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblEmptyFavorites.Visible = false;
            // 
            // FavoritesForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 18F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(246)))), ((int)(((byte)(250)))));
            this.ClientSize = new System.Drawing.Size(1000, 650);
            this.Controls.Add(this.lblEmptyFavorites);
            this.Controls.Add(this.dgvFavorites);
            this.Controls.Add(this.pnlFavoriteActions);
            this.Controls.Add(this.lblFavoritesTitle);
            this.Font = new System.Drawing.Font("Tahoma", 11F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "FavoritesForm";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.RightToLeftLayout = true;
            this.StartPosition = System.Windows.Forms.FormStartPosition.Manual;
            this.Text = "العملات المفضلة | نظام تحويل العملات";
            ((System.ComponentModel.ISupportInitialize)(this.dgvFavorites)).EndInit();
            this.pnlFavoriteActions.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblFavoritesTitle;
        private System.Windows.Forms.Button btnUseFavorite;
        private System.Windows.Forms.Button btnDeleteFavorite;
        private System.Windows.Forms.DataGridView dgvFavorites;
        private System.Windows.Forms.Panel pnlFavoriteActions;
        private System.Windows.Forms.Label lblEmptyFavorites;
        private System.Windows.Forms.DataGridViewTextBoxColumn colFromCurrency;
        private System.Windows.Forms.DataGridViewTextBoxColumn colToCurrency;
    }
}