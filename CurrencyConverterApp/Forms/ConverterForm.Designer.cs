namespace CurrencyConverterApp.Forms
{
    partial class ConverterForm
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
            this.lblConverterTitle = new System.Windows.Forms.Label();
            this.lblLatestDateTitle = new System.Windows.Forms.Label();
            this.lblLatestDate = new System.Windows.Forms.Label();
            this.pnlConverter = new System.Windows.Forms.Panel();
            this.lblConversionMessage = new System.Windows.Forms.Label();
            this.btnConvert = new System.Windows.Forms.Button();
            this.btnAddFavorite = new System.Windows.Forms.Button();
            this.btnSwapCurrencies = new System.Windows.Forms.Button();
            this.txtResult = new System.Windows.Forms.TextBox();
            this.txtAmount = new System.Windows.Forms.TextBox();
            this.cmbToCurrency = new System.Windows.Forms.ComboBox();
            this.cmbFromCurrency = new System.Windows.Forms.ComboBox();
            this.lblResult = new System.Windows.Forms.Label();
            this.lblAmount = new System.Windows.Forms.Label();
            this.lblToCurrency = new System.Windows.Forms.Label();
            this.lblFromCurrency = new System.Windows.Forms.Label();
            this.pnlConverter.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblConverterTitle
            // 
            this.lblConverterTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblConverterTitle.Font = new System.Drawing.Font("Tahoma", 20F, System.Drawing.FontStyle.Bold);
            this.lblConverterTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(36)))));
            this.lblConverterTitle.Location = new System.Drawing.Point(0, 0);
            this.lblConverterTitle.Name = "lblConverterTitle";
            this.lblConverterTitle.Size = new System.Drawing.Size(1000, 56);
            this.lblConverterTitle.TabIndex = 1;
            this.lblConverterTitle.Text = "تحويل العملات";
            this.lblConverterTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblLatestDateTitle
            // 
            this.lblLatestDateTitle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.lblLatestDateTitle.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Bold);
            this.lblLatestDateTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(70)))), ((int)(((byte)(70)))));
            this.lblLatestDateTitle.Location = new System.Drawing.Point(38, 76);
            this.lblLatestDateTitle.Name = "lblLatestDateTitle";
            this.lblLatestDateTitle.Size = new System.Drawing.Size(190, 35);
            this.lblLatestDateTitle.TabIndex = 2;
            this.lblLatestDateTitle.Text = "أحدث تاريخ للأسعار";
            this.lblLatestDateTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblLatestDate
            // 
            this.lblLatestDate.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.lblLatestDate.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Bold);
            this.lblLatestDate.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(150)))), ((int)(((byte)(136)))));
            this.lblLatestDate.Location = new System.Drawing.Point(806, 76);
            this.lblLatestDate.Name = "lblLatestDate";
            this.lblLatestDate.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.lblLatestDate.Size = new System.Drawing.Size(160, 35);
            this.lblLatestDate.TabIndex = 2;
            this.lblLatestDate.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pnlConverter
            // 
            this.pnlConverter.BackColor = System.Drawing.Color.White;
            this.pnlConverter.Controls.Add(this.lblConversionMessage);
            this.pnlConverter.Controls.Add(this.btnConvert);
            this.pnlConverter.Controls.Add(this.btnAddFavorite);
            this.pnlConverter.Controls.Add(this.btnSwapCurrencies);
            this.pnlConverter.Controls.Add(this.txtResult);
            this.pnlConverter.Controls.Add(this.txtAmount);
            this.pnlConverter.Controls.Add(this.cmbToCurrency);
            this.pnlConverter.Controls.Add(this.cmbFromCurrency);
            this.pnlConverter.Controls.Add(this.lblResult);
            this.pnlConverter.Controls.Add(this.lblAmount);
            this.pnlConverter.Controls.Add(this.lblToCurrency);
            this.pnlConverter.Controls.Add(this.lblFromCurrency);
            this.pnlConverter.Location = new System.Drawing.Point(39, 114);
            this.pnlConverter.Name = "pnlConverter";
            this.pnlConverter.Size = new System.Drawing.Size(922, 541);
            this.pnlConverter.TabIndex = 3;
            // 
            // lblConversionMessage
            // 
            this.lblConversionMessage.Font = new System.Drawing.Font("Tahoma", 11F, System.Drawing.FontStyle.Bold);
            this.lblConversionMessage.ForeColor = System.Drawing.Color.Red;
            this.lblConversionMessage.Location = new System.Drawing.Point(263, 419);
            this.lblConversionMessage.Name = "lblConversionMessage";
            this.lblConversionMessage.Size = new System.Drawing.Size(395, 30);
            this.lblConversionMessage.TabIndex = 0;
            this.lblConversionMessage.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnConvert
            // 
            this.btnConvert.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(150)))), ((int)(((byte)(136)))));
            this.btnConvert.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnConvert.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnConvert.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Bold);
            this.btnConvert.ForeColor = System.Drawing.Color.White;
            this.btnConvert.Location = new System.Drawing.Point(476, 365);
            this.btnConvert.Name = "btnConvert";
            this.btnConvert.Size = new System.Drawing.Size(182, 40);
            this.btnConvert.TabIndex = 3;
            this.btnConvert.Text = "⇄ تحويل";
            this.btnConvert.UseVisualStyleBackColor = true;
            this.btnConvert.Click += new System.EventHandler(this.btnConvert_Click);
            // 
            // btnAddFavorite
            // 
            this.btnAddFavorite.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(150)))), ((int)(((byte)(136)))));
            this.btnAddFavorite.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAddFavorite.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddFavorite.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Bold);
            this.btnAddFavorite.ForeColor = System.Drawing.Color.White;
            this.btnAddFavorite.Location = new System.Drawing.Point(264, 365);
            this.btnAddFavorite.Name = "btnAddFavorite";
            this.btnAddFavorite.Size = new System.Drawing.Size(182, 40);
            this.btnAddFavorite.TabIndex = 3;
            this.btnAddFavorite.Text = "★ إضافة إلى المفضلة";
            this.btnAddFavorite.UseVisualStyleBackColor = true;
            this.btnAddFavorite.Click += new System.EventHandler(this.btnAddFavorite_Click);
            // 
            // btnSwapCurrencies
            // 
            this.btnSwapCurrencies.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSwapCurrencies.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSwapCurrencies.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Bold);
            this.btnSwapCurrencies.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(150)))), ((int)(((byte)(136)))));
            this.btnSwapCurrencies.Location = new System.Drawing.Point(264, 160);
            this.btnSwapCurrencies.Name = "btnSwapCurrencies";
            this.btnSwapCurrencies.Size = new System.Drawing.Size(394, 40);
            this.btnSwapCurrencies.TabIndex = 3;
            this.btnSwapCurrencies.Text = "↑↓ تبديل العملات";
            this.btnSwapCurrencies.UseVisualStyleBackColor = true;
            this.btnSwapCurrencies.Click += new System.EventHandler(this.btnSwapCurrencies_Click);
            // 
            // txtResult
            // 
            this.txtResult.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.txtResult.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtResult.Font = new System.Drawing.Font("Tahoma", 15F, System.Drawing.FontStyle.Bold);
            this.txtResult.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(150)))), ((int)(((byte)(136)))));
            this.txtResult.Location = new System.Drawing.Point(263, 318);
            this.txtResult.Multiline = true;
            this.txtResult.Name = "txtResult";
            this.txtResult.ReadOnly = true;
            this.txtResult.Size = new System.Drawing.Size(394, 32);
            this.txtResult.TabIndex = 2;
            this.txtResult.Text = "100";
            // 
            // txtAmount
            // 
            this.txtAmount.BackColor = System.Drawing.Color.White;
            this.txtAmount.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtAmount.Font = new System.Drawing.Font("Tahoma", 15F);
            this.txtAmount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(70)))), ((int)(((byte)(70)))));
            this.txtAmount.Location = new System.Drawing.Point(263, 112);
            this.txtAmount.Multiline = true;
            this.txtAmount.Name = "txtAmount";
            this.txtAmount.Size = new System.Drawing.Size(393, 32);
            this.txtAmount.TabIndex = 2;
            this.txtAmount.Text = "100";
            this.txtAmount.TextChanged += new System.EventHandler(this.txtAmount_TextChanged);
            // 
            // cmbToCurrency
            // 
            this.cmbToCurrency.BackColor = System.Drawing.Color.White;
            this.cmbToCurrency.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbToCurrency.Font = new System.Drawing.Font("Tahoma", 15F);
            this.cmbToCurrency.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(70)))), ((int)(((byte)(70)))));
            this.cmbToCurrency.FormattingEnabled = true;
            this.cmbToCurrency.Location = new System.Drawing.Point(264, 250);
            this.cmbToCurrency.Name = "cmbToCurrency";
            this.cmbToCurrency.Size = new System.Drawing.Size(394, 32);
            this.cmbToCurrency.TabIndex = 1;
            // 
            // cmbFromCurrency
            // 
            this.cmbFromCurrency.BackColor = System.Drawing.Color.White;
            this.cmbFromCurrency.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbFromCurrency.Font = new System.Drawing.Font("Tahoma", 15F);
            this.cmbFromCurrency.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(70)))), ((int)(((byte)(70)))));
            this.cmbFromCurrency.FormattingEnabled = true;
            this.cmbFromCurrency.Location = new System.Drawing.Point(263, 44);
            this.cmbFromCurrency.Name = "cmbFromCurrency";
            this.cmbFromCurrency.Size = new System.Drawing.Size(393, 32);
            this.cmbFromCurrency.TabIndex = 1;
            // 
            // lblResult
            // 
            this.lblResult.Font = new System.Drawing.Font("Tahoma", 15F, System.Drawing.FontStyle.Bold);
            this.lblResult.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(70)))), ((int)(((byte)(70)))));
            this.lblResult.Location = new System.Drawing.Point(459, 285);
            this.lblResult.Name = "lblResult";
            this.lblResult.Size = new System.Drawing.Size(200, 30);
            this.lblResult.TabIndex = 0;
            this.lblResult.Text = "المبلغ بعد التحويل";
            this.lblResult.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblAmount
            // 
            this.lblAmount.Font = new System.Drawing.Font("Tahoma", 15F, System.Drawing.FontStyle.Bold);
            this.lblAmount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(70)))), ((int)(((byte)(70)))));
            this.lblAmount.Location = new System.Drawing.Point(459, 79);
            this.lblAmount.Name = "lblAmount";
            this.lblAmount.Size = new System.Drawing.Size(200, 30);
            this.lblAmount.TabIndex = 0;
            this.lblAmount.Text = "المبلغ";
            this.lblAmount.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblToCurrency
            // 
            this.lblToCurrency.Font = new System.Drawing.Font("Tahoma", 15F, System.Drawing.FontStyle.Bold);
            this.lblToCurrency.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(70)))), ((int)(((byte)(70)))));
            this.lblToCurrency.Location = new System.Drawing.Point(459, 217);
            this.lblToCurrency.Name = "lblToCurrency";
            this.lblToCurrency.Size = new System.Drawing.Size(200, 30);
            this.lblToCurrency.TabIndex = 0;
            this.lblToCurrency.Text = "إلى العملة";
            this.lblToCurrency.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblFromCurrency
            // 
            this.lblFromCurrency.Font = new System.Drawing.Font("Tahoma", 15F, System.Drawing.FontStyle.Bold);
            this.lblFromCurrency.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(70)))), ((int)(((byte)(70)))));
            this.lblFromCurrency.Location = new System.Drawing.Point(459, 11);
            this.lblFromCurrency.Name = "lblFromCurrency";
            this.lblFromCurrency.Size = new System.Drawing.Size(200, 30);
            this.lblFromCurrency.TabIndex = 0;
            this.lblFromCurrency.Text = "من العملة";
            this.lblFromCurrency.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // ConverterForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.ClientSize = new System.Drawing.Size(1000, 650);
            this.Controls.Add(this.lblConverterTitle);
            this.Controls.Add(this.pnlConverter);
            this.Controls.Add(this.lblLatestDateTitle);
            this.Controls.Add(this.lblLatestDate);
            this.Font = new System.Drawing.Font("Tahoma", 10F);
            this.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "ConverterForm";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.RightToLeftLayout = true;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "تحويل العملات | نظام تحويل العملات";
            this.Load += new System.EventHandler(this.ConverterForm_Load);
            this.pnlConverter.ResumeLayout(false);
            this.pnlConverter.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label lblConverterTitle;
        private System.Windows.Forms.Label lblLatestDateTitle;
        private System.Windows.Forms.Label lblLatestDate;
        private System.Windows.Forms.Panel pnlConverter;
        private System.Windows.Forms.Label lblFromCurrency;
        private System.Windows.Forms.ComboBox cmbFromCurrency;
        private System.Windows.Forms.Label lblAmount;
        private System.Windows.Forms.TextBox txtAmount;
        private System.Windows.Forms.Button btnSwapCurrencies;
        private System.Windows.Forms.TextBox txtResult;
        private System.Windows.Forms.ComboBox cmbToCurrency;
        private System.Windows.Forms.Label lblResult;
        private System.Windows.Forms.Label lblToCurrency;
        private System.Windows.Forms.Button btnAddFavorite;
        private System.Windows.Forms.Label lblConversionMessage;
        private System.Windows.Forms.Button btnConvert;
    }
}