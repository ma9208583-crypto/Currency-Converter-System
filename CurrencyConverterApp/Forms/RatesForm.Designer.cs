namespace CurrencyConverterApp.Forms
{
    partial class RatesForm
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
            this.lblRatesTitle = new System.Windows.Forms.Label();
            this.pnlRatesControls = new System.Windows.Forms.Panel();
            this.lblDateTitle = new System.Windows.Forms.Label();
            this.btnImportJson = new System.Windows.Forms.Button();
            this.cmbRatesDate = new System.Windows.Forms.ComboBox();
            this.lblRatesSummary = new System.Windows.Forms.Label();
            this.dgvRates = new System.Windows.Forms.DataGridView();
            this.pnlRatesControls.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRates)).BeginInit();
            this.SuspendLayout();
            // 
            // lblRatesTitle
            // 
            this.lblRatesTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblRatesTitle.Font = new System.Drawing.Font("Tahoma", 20F, System.Drawing.FontStyle.Bold);
            this.lblRatesTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(36)))));
            this.lblRatesTitle.Location = new System.Drawing.Point(0, 0);
            this.lblRatesTitle.Name = "lblRatesTitle";
            this.lblRatesTitle.Size = new System.Drawing.Size(1000, 56);
            this.lblRatesTitle.TabIndex = 0;
            this.lblRatesTitle.Text = "أسعار العملات اليومية";
            this.lblRatesTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pnlRatesControls
            // 
            this.pnlRatesControls.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.pnlRatesControls.Controls.Add(this.lblDateTitle);
            this.pnlRatesControls.Controls.Add(this.btnImportJson);
            this.pnlRatesControls.Controls.Add(this.cmbRatesDate);
            this.pnlRatesControls.Location = new System.Drawing.Point(30, 100);
            this.pnlRatesControls.Name = "pnlRatesControls";
            this.pnlRatesControls.Padding = new System.Windows.Forms.Padding(10);
            this.pnlRatesControls.Size = new System.Drawing.Size(950, 75);
            this.pnlRatesControls.TabIndex = 1;
            // 
            // lblDateTitle
            // 
            this.lblDateTitle.Dock = System.Windows.Forms.DockStyle.Right;
            this.lblDateTitle.Font = new System.Drawing.Font("Tahoma", 11F, System.Drawing.FontStyle.Bold);
            this.lblDateTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(36)))));
            this.lblDateTitle.Location = new System.Drawing.Point(840, 10);
            this.lblDateTitle.Name = "lblDateTitle";
            this.lblDateTitle.Size = new System.Drawing.Size(100, 55);
            this.lblDateTitle.TabIndex = 2;
            this.lblDateTitle.Text = "التاريخ:";
            this.lblDateTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnImportJson
            // 
            this.btnImportJson.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(150)))), ((int)(((byte)(136)))));
            this.btnImportJson.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnImportJson.Dock = System.Windows.Forms.DockStyle.Left;
            this.btnImportJson.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnImportJson.Font = new System.Drawing.Font("Tahoma", 11F, System.Drawing.FontStyle.Bold);
            this.btnImportJson.ForeColor = System.Drawing.Color.White;
            this.btnImportJson.Location = new System.Drawing.Point(10, 10);
            this.btnImportJson.Name = "btnImportJson";
            this.btnImportJson.Size = new System.Drawing.Size(244, 55);
            this.btnImportJson.TabIndex = 0;
            this.btnImportJson.Text = "استيراد JSON";
            this.btnImportJson.UseVisualStyleBackColor = false;
            this.btnImportJson.Click += new System.EventHandler(this.btnImportJson_Click);
            // 
            // cmbRatesDate
            // 
            this.cmbRatesDate.BackColor = System.Drawing.Color.White;
            this.cmbRatesDate.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbRatesDate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbRatesDate.Font = new System.Drawing.Font("Tahoma", 11F);
            this.cmbRatesDate.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(36)))));
            this.cmbRatesDate.FormattingEnabled = true;
            this.cmbRatesDate.Location = new System.Drawing.Point(480, 25);
            this.cmbRatesDate.Name = "cmbRatesDate";
            this.cmbRatesDate.Size = new System.Drawing.Size(354, 26);
            this.cmbRatesDate.TabIndex = 1;
            // 
            // lblRatesSummary
            // 
            this.lblRatesSummary.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Bold);
            this.lblRatesSummary.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(70)))), ((int)(((byte)(70)))));
            this.lblRatesSummary.Location = new System.Drawing.Point(30, 188);
            this.lblRatesSummary.Name = "lblRatesSummary";
            this.lblRatesSummary.Size = new System.Drawing.Size(950, 35);
            this.lblRatesSummary.TabIndex = 2;
            this.lblRatesSummary.Text = "تاريخ الأسعار: 05-12-2026 | عدد العملات: 11";
            this.lblRatesSummary.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // dgvRates
            // 
            this.dgvRates.AllowUserToAddRows = false;
            this.dgvRates.AllowUserToDeleteRows = false;
            this.dgvRates.AllowUserToResizeColumns = false;
            this.dgvRates.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgvRates.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvRates.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvRates.BackgroundColor = System.Drawing.Color.White;
            this.dgvRates.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvRates.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvRates.Location = new System.Drawing.Point(30, 235);
            this.dgvRates.MultiSelect = false;
            this.dgvRates.Name = "dgvRates";
            this.dgvRates.ReadOnly = true;
            this.dgvRates.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            this.dgvRates.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvRates.Size = new System.Drawing.Size(950, 400);
            this.dgvRates.TabIndex = 3;
            // 
            // RatesForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.ClientSize = new System.Drawing.Size(1000, 650);
            this.Controls.Add(this.lblRatesSummary);
            this.Controls.Add(this.dgvRates);
            this.Controls.Add(this.lblRatesTitle);
            this.Controls.Add(this.pnlRatesControls);
            this.Font = new System.Drawing.Font("Tahoma", 10F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "RatesForm";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.RightToLeftLayout = true;
            this.Text = "أسعار العملات | نظام تحويل العملات";
            this.pnlRatesControls.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvRates)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label lblRatesTitle;
        private System.Windows.Forms.Panel pnlRatesControls;
        private System.Windows.Forms.Button btnImportJson;
        private System.Windows.Forms.ComboBox cmbRatesDate;
        private System.Windows.Forms.Label lblDateTitle;
        private System.Windows.Forms.Label lblRatesSummary;
        private System.Windows.Forms.DataGridView dgvRates;
    }
}