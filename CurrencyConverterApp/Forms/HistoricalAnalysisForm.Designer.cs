namespace CurrencyConverterApp.Forms
{
    partial class HistoricalAnalysisForm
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
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea2 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend2 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series2 = new System.Windows.Forms.DataVisualization.Charting.Series();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblFromDate = new System.Windows.Forms.Label();
            this.dtpFromDate = new System.Windows.Forms.DateTimePicker();
            this.cmbCurrency = new System.Windows.Forms.ComboBox();
            this.btnShowChart = new System.Windows.Forms.Button();
            this.pnlFilters = new System.Windows.Forms.Panel();
            this.dtpToDate = new System.Windows.Forms.DateTimePicker();
            this.lblCurrency = new System.Windows.Forms.Label();
            this.lblToDate = new System.Windows.Forms.Label();
            this.chartHistorical = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.pnlDays = new System.Windows.Forms.Panel();
            this.lblDaysValue = new System.Windows.Forms.Label();
            this.lblDaysTitle = new System.Windows.Forms.Label();
            this.lblDaysIcon = new System.Windows.Forms.Label();
            this.pnlMin = new System.Windows.Forms.Panel();
            this.lblMinValue = new System.Windows.Forms.Label();
            this.lblMinTitle = new System.Windows.Forms.Label();
            this.lblMinIcon = new System.Windows.Forms.Label();
            this.pnlMax = new System.Windows.Forms.Panel();
            this.lblMaxValue = new System.Windows.Forms.Label();
            this.lblMaxTitle = new System.Windows.Forms.Label();
            this.lblMaxIcon = new System.Windows.Forms.Label();
            this.pnlAverage = new System.Windows.Forms.Panel();
            this.lblAverageValue = new System.Windows.Forms.Label();
            this.lblAverageTitle = new System.Windows.Forms.Label();
            this.lblAverageIcon = new System.Windows.Forms.Label();
            this.pnlStatistics = new System.Windows.Forms.Panel();
            this.pnlConverterCardAccent = new System.Windows.Forms.Panel();
            this.panel1 = new System.Windows.Forms.Panel();
            this.panel2 = new System.Windows.Forms.Panel();
            this.panel3 = new System.Windows.Forms.Panel();
            this.pnlFilters.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chartHistorical)).BeginInit();
            this.pnlDays.SuspendLayout();
            this.pnlMin.SuspendLayout();
            this.pnlMax.SuspendLayout();
            this.pnlAverage.SuspendLayout();
            this.pnlStatistics.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTitle.Font = new System.Drawing.Font("Tahoma", 20F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(36)))));
            this.lblTitle.Location = new System.Drawing.Point(0, 0);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(1100, 56);
            this.lblTitle.TabIndex = 3;
            this.lblTitle.Text = "التحليل التاريخي مقابل الدولار";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblFromDate
            // 
            this.lblFromDate.AutoSize = true;
            this.lblFromDate.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Bold);
            this.lblFromDate.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(36)))));
            this.lblFromDate.Location = new System.Drawing.Point(820, 7);
            this.lblFromDate.Name = "lblFromDate";
            this.lblFromDate.Size = new System.Drawing.Size(64, 17);
            this.lblFromDate.TabIndex = 4;
            this.lblFromDate.Text = "من تاريخ";
            this.lblFromDate.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // dtpFromDate
            // 
            this.dtpFromDate.CustomFormat = "dd/MM/yyyy";
            this.dtpFromDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpFromDate.Location = new System.Drawing.Point(731, 36);
            this.dtpFromDate.Name = "dtpFromDate";
            this.dtpFromDate.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.dtpFromDate.RightToLeftLayout = true;
            this.dtpFromDate.Size = new System.Drawing.Size(150, 24);
            this.dtpFromDate.TabIndex = 5;
            // 
            // cmbCurrency
            // 
            this.cmbCurrency.BackColor = System.Drawing.Color.White;
            this.cmbCurrency.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCurrency.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(58)))), ((int)(((byte)(82)))));
            this.cmbCurrency.FormattingEnabled = true;
            this.cmbCurrency.Items.AddRange(new object[] {
            "AED",
            "",
            "BHD",
            "",
            "EGP",
            "",
            "ILS",
            "",
            "JOD",
            "",
            "KWD",
            "",
            "OMR",
            "",
            "QAR",
            "",
            "SAR",
            "",
            "TRY"});
            this.cmbCurrency.Location = new System.Drawing.Point(394, 36);
            this.cmbCurrency.Name = "cmbCurrency";
            this.cmbCurrency.Size = new System.Drawing.Size(130, 24);
            this.cmbCurrency.TabIndex = 6;
            // 
            // btnShowChart
            // 
            this.btnShowChart.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(150)))), ((int)(((byte)(136)))));
            this.btnShowChart.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnShowChart.FlatAppearance.BorderSize = 0;
            this.btnShowChart.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnShowChart.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Bold);
            this.btnShowChart.ForeColor = System.Drawing.Color.White;
            this.btnShowChart.Location = new System.Drawing.Point(216, 28);
            this.btnShowChart.Name = "btnShowChart";
            this.btnShowChart.Size = new System.Drawing.Size(150, 38);
            this.btnShowChart.TabIndex = 7;
            this.btnShowChart.Text = "عرض الرسم البياني";
            this.btnShowChart.UseVisualStyleBackColor = false;
            this.btnShowChart.Click += new System.EventHandler(this.btnShowChart_Click);
            // 
            // pnlFilters
            // 
            this.pnlFilters.BackColor = System.Drawing.Color.White;
            this.pnlFilters.Controls.Add(this.btnShowChart);
            this.pnlFilters.Controls.Add(this.dtpToDate);
            this.pnlFilters.Controls.Add(this.dtpFromDate);
            this.pnlFilters.Controls.Add(this.cmbCurrency);
            this.pnlFilters.Controls.Add(this.lblCurrency);
            this.pnlFilters.Controls.Add(this.lblToDate);
            this.pnlFilters.Controls.Add(this.lblFromDate);
            this.pnlFilters.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlFilters.Font = new System.Drawing.Font("Tahoma", 10F);
            this.pnlFilters.Location = new System.Drawing.Point(0, 56);
            this.pnlFilters.Name = "pnlFilters";
            this.pnlFilters.Padding = new System.Windows.Forms.Padding(10);
            this.pnlFilters.Size = new System.Drawing.Size(1100, 89);
            this.pnlFilters.TabIndex = 8;
            // 
            // dtpToDate
            // 
            this.dtpToDate.CustomFormat = "dd/MM/yyyy";
            this.dtpToDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpToDate.Location = new System.Drawing.Point(553, 36);
            this.dtpToDate.Name = "dtpToDate";
            this.dtpToDate.RightToLeftLayout = true;
            this.dtpToDate.Size = new System.Drawing.Size(150, 24);
            this.dtpToDate.TabIndex = 5;
            // 
            // lblCurrency
            // 
            this.lblCurrency.AutoSize = true;
            this.lblCurrency.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Bold);
            this.lblCurrency.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(36)))));
            this.lblCurrency.Location = new System.Drawing.Point(479, 7);
            this.lblCurrency.Name = "lblCurrency";
            this.lblCurrency.Size = new System.Drawing.Size(48, 17);
            this.lblCurrency.TabIndex = 4;
            this.lblCurrency.Text = "العملة";
            this.lblCurrency.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblToDate
            // 
            this.lblToDate.AutoSize = true;
            this.lblToDate.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Bold);
            this.lblToDate.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(36)))));
            this.lblToDate.Location = new System.Drawing.Point(638, 7);
            this.lblToDate.Name = "lblToDate";
            this.lblToDate.Size = new System.Drawing.Size(68, 17);
            this.lblToDate.TabIndex = 4;
            this.lblToDate.Text = "إلى تاريخ";
            this.lblToDate.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // chartHistorical
            // 
            this.chartHistorical.BorderlineColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(227)))), ((int)(((byte)(234)))));
            this.chartHistorical.BorderlineDashStyle = System.Windows.Forms.DataVisualization.Charting.ChartDashStyle.Solid;
            chartArea2.Name = "ChartArea1";
            this.chartHistorical.ChartAreas.Add(chartArea2);
            this.chartHistorical.Dock = System.Windows.Forms.DockStyle.Top;
            legend2.Name = "Legend1";
            this.chartHistorical.Legends.Add(legend2);
            this.chartHistorical.Location = new System.Drawing.Point(0, 145);
            this.chartHistorical.Name = "chartHistorical";
            series2.ChartArea = "ChartArea1";
            series2.Legend = "Legend1";
            series2.Name = "Series1";
            this.chartHistorical.Series.Add(series2);
            this.chartHistorical.Size = new System.Drawing.Size(1100, 250);
            this.chartHistorical.TabIndex = 9;
            this.chartHistorical.Text = "تحليل الأسعار";
            // 
            // pnlDays
            // 
            this.pnlDays.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlDays.BackColor = System.Drawing.Color.White;
            this.pnlDays.Controls.Add(this.lblDaysValue);
            this.pnlDays.Controls.Add(this.lblDaysTitle);
            this.pnlDays.Controls.Add(this.lblDaysIcon);
            this.pnlDays.Controls.Add(this.pnlConverterCardAccent);
            this.pnlDays.Location = new System.Drawing.Point(900, 6);
            this.pnlDays.Name = "pnlDays";
            this.pnlDays.Size = new System.Drawing.Size(170, 70);
            this.pnlDays.TabIndex = 10;
            // 
            // lblDaysValue
            // 
            this.lblDaysValue.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblDaysValue.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold);
            this.lblDaysValue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(77)))), ((int)(((byte)(64)))));
            this.lblDaysValue.Location = new System.Drawing.Point(0, 34);
            this.lblDaysValue.Name = "lblDaysValue";
            this.lblDaysValue.Size = new System.Drawing.Size(126, 36);
            this.lblDaysValue.TabIndex = 0;
            this.lblDaysValue.Text = "0";
            this.lblDaysValue.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblDaysTitle
            // 
            this.lblDaysTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblDaysTitle.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Bold);
            this.lblDaysTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(105)))), ((int)(((byte)(92)))));
            this.lblDaysTitle.Location = new System.Drawing.Point(0, 0);
            this.lblDaysTitle.Name = "lblDaysTitle";
            this.lblDaysTitle.Size = new System.Drawing.Size(126, 33);
            this.lblDaysTitle.TabIndex = 0;
            this.lblDaysTitle.Text = "عدد الأيام";
            this.lblDaysTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblDaysIcon
            // 
            this.lblDaysIcon.Dock = System.Windows.Forms.DockStyle.Right;
            this.lblDaysIcon.Font = new System.Drawing.Font("Tahoma", 16F);
            this.lblDaysIcon.ForeColor = System.Drawing.Color.Red;
            this.lblDaysIcon.Location = new System.Drawing.Point(126, 0);
            this.lblDaysIcon.Name = "lblDaysIcon";
            this.lblDaysIcon.Size = new System.Drawing.Size(40, 70);
            this.lblDaysIcon.TabIndex = 1;
            this.lblDaysIcon.Text = "📅";
            this.lblDaysIcon.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnlMin
            // 
            this.pnlMin.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlMin.BackColor = System.Drawing.Color.White;
            this.pnlMin.Controls.Add(this.lblMinValue);
            this.pnlMin.Controls.Add(this.lblMinTitle);
            this.pnlMin.Controls.Add(this.lblMinIcon);
            this.pnlMin.Controls.Add(this.panel1);
            this.pnlMin.Location = new System.Drawing.Point(680, 6);
            this.pnlMin.Name = "pnlMin";
            this.pnlMin.Size = new System.Drawing.Size(170, 70);
            this.pnlMin.TabIndex = 10;
            // 
            // lblMinValue
            // 
            this.lblMinValue.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblMinValue.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold);
            this.lblMinValue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(77)))), ((int)(((byte)(64)))));
            this.lblMinValue.Location = new System.Drawing.Point(0, 33);
            this.lblMinValue.Name = "lblMinValue";
            this.lblMinValue.Size = new System.Drawing.Size(126, 37);
            this.lblMinValue.TabIndex = 0;
            this.lblMinValue.Text = "0.0000";
            this.lblMinValue.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblMinTitle
            // 
            this.lblMinTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblMinTitle.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Bold);
            this.lblMinTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(105)))), ((int)(((byte)(92)))));
            this.lblMinTitle.Location = new System.Drawing.Point(0, 0);
            this.lblMinTitle.Name = "lblMinTitle";
            this.lblMinTitle.Size = new System.Drawing.Size(126, 32);
            this.lblMinTitle.TabIndex = 0;
            this.lblMinTitle.Text = "أدنى سعر";
            this.lblMinTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblMinIcon
            // 
            this.lblMinIcon.Dock = System.Windows.Forms.DockStyle.Right;
            this.lblMinIcon.Font = new System.Drawing.Font("Tahoma", 20F);
            this.lblMinIcon.ForeColor = System.Drawing.Color.Red;
            this.lblMinIcon.Location = new System.Drawing.Point(126, 0);
            this.lblMinIcon.Name = "lblMinIcon";
            this.lblMinIcon.Size = new System.Drawing.Size(40, 70);
            this.lblMinIcon.TabIndex = 2;
            this.lblMinIcon.Text = "⬊";
            this.lblMinIcon.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnlMax
            // 
            this.pnlMax.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlMax.BackColor = System.Drawing.Color.White;
            this.pnlMax.Controls.Add(this.lblMaxValue);
            this.pnlMax.Controls.Add(this.lblMaxTitle);
            this.pnlMax.Controls.Add(this.lblMaxIcon);
            this.pnlMax.Controls.Add(this.panel2);
            this.pnlMax.Location = new System.Drawing.Point(460, 6);
            this.pnlMax.Name = "pnlMax";
            this.pnlMax.Size = new System.Drawing.Size(170, 70);
            this.pnlMax.TabIndex = 10;
            // 
            // lblMaxValue
            // 
            this.lblMaxValue.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblMaxValue.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold);
            this.lblMaxValue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(77)))), ((int)(((byte)(64)))));
            this.lblMaxValue.Location = new System.Drawing.Point(0, 34);
            this.lblMaxValue.Name = "lblMaxValue";
            this.lblMaxValue.Size = new System.Drawing.Size(126, 36);
            this.lblMaxValue.TabIndex = 0;
            this.lblMaxValue.Text = "0.0000";
            this.lblMaxValue.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblMaxTitle
            // 
            this.lblMaxTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblMaxTitle.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Bold);
            this.lblMaxTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(105)))), ((int)(((byte)(92)))));
            this.lblMaxTitle.Location = new System.Drawing.Point(0, 0);
            this.lblMaxTitle.Name = "lblMaxTitle";
            this.lblMaxTitle.Size = new System.Drawing.Size(126, 32);
            this.lblMaxTitle.TabIndex = 0;
            this.lblMaxTitle.Text = "أعلى سعر";
            this.lblMaxTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblMaxIcon
            // 
            this.lblMaxIcon.Dock = System.Windows.Forms.DockStyle.Right;
            this.lblMaxIcon.Font = new System.Drawing.Font("Tahoma", 20F);
            this.lblMaxIcon.ForeColor = System.Drawing.Color.Red;
            this.lblMaxIcon.Location = new System.Drawing.Point(126, 0);
            this.lblMaxIcon.Name = "lblMaxIcon";
            this.lblMaxIcon.Size = new System.Drawing.Size(40, 70);
            this.lblMaxIcon.TabIndex = 2;
            this.lblMaxIcon.Text = "⬈";
            this.lblMaxIcon.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnlAverage
            // 
            this.pnlAverage.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlAverage.BackColor = System.Drawing.Color.White;
            this.pnlAverage.Controls.Add(this.lblAverageValue);
            this.pnlAverage.Controls.Add(this.lblAverageTitle);
            this.pnlAverage.Controls.Add(this.lblAverageIcon);
            this.pnlAverage.Controls.Add(this.panel3);
            this.pnlAverage.Location = new System.Drawing.Point(240, 6);
            this.pnlAverage.Name = "pnlAverage";
            this.pnlAverage.Size = new System.Drawing.Size(170, 70);
            this.pnlAverage.TabIndex = 10;
            // 
            // lblAverageValue
            // 
            this.lblAverageValue.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblAverageValue.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold);
            this.lblAverageValue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(77)))), ((int)(((byte)(64)))));
            this.lblAverageValue.Location = new System.Drawing.Point(0, 33);
            this.lblAverageValue.Name = "lblAverageValue";
            this.lblAverageValue.Size = new System.Drawing.Size(126, 37);
            this.lblAverageValue.TabIndex = 0;
            this.lblAverageValue.Text = "0.0000";
            this.lblAverageValue.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblAverageTitle
            // 
            this.lblAverageTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblAverageTitle.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Bold);
            this.lblAverageTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(105)))), ((int)(((byte)(92)))));
            this.lblAverageTitle.Location = new System.Drawing.Point(0, 0);
            this.lblAverageTitle.Name = "lblAverageTitle";
            this.lblAverageTitle.Size = new System.Drawing.Size(126, 33);
            this.lblAverageTitle.TabIndex = 0;
            this.lblAverageTitle.Text = "متوسط السعر";
            this.lblAverageTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblAverageIcon
            // 
            this.lblAverageIcon.Dock = System.Windows.Forms.DockStyle.Right;
            this.lblAverageIcon.Font = new System.Drawing.Font("Tahoma", 20F);
            this.lblAverageIcon.ForeColor = System.Drawing.Color.Red;
            this.lblAverageIcon.Location = new System.Drawing.Point(126, 0);
            this.lblAverageIcon.Name = "lblAverageIcon";
            this.lblAverageIcon.Size = new System.Drawing.Size(40, 70);
            this.lblAverageIcon.TabIndex = 2;
            this.lblAverageIcon.Text = "📊";
            this.lblAverageIcon.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnlStatistics
            // 
            this.pnlStatistics.Controls.Add(this.pnlMin);
            this.pnlStatistics.Controls.Add(this.pnlMax);
            this.pnlStatistics.Controls.Add(this.pnlAverage);
            this.pnlStatistics.Controls.Add(this.pnlDays);
            this.pnlStatistics.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlStatistics.Location = new System.Drawing.Point(0, 395);
            this.pnlStatistics.Name = "pnlStatistics";
            this.pnlStatistics.Size = new System.Drawing.Size(1100, 79);
            this.pnlStatistics.TabIndex = 11;
            // 
            // pnlConverterCardAccent
            // 
            this.pnlConverterCardAccent.BackColor = System.Drawing.Color.Aqua;
            this.pnlConverterCardAccent.Dock = System.Windows.Forms.DockStyle.Right;
            this.pnlConverterCardAccent.Location = new System.Drawing.Point(166, 0);
            this.pnlConverterCardAccent.Name = "pnlConverterCardAccent";
            this.pnlConverterCardAccent.Size = new System.Drawing.Size(4, 70);
            this.pnlConverterCardAccent.TabIndex = 12;
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.Aqua;
            this.panel1.Dock = System.Windows.Forms.DockStyle.Right;
            this.panel1.Location = new System.Drawing.Point(166, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(4, 70);
            this.panel1.TabIndex = 13;
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.Aqua;
            this.panel2.Dock = System.Windows.Forms.DockStyle.Right;
            this.panel2.Location = new System.Drawing.Point(166, 0);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(4, 70);
            this.panel2.TabIndex = 13;
            // 
            // panel3
            // 
            this.panel3.BackColor = System.Drawing.Color.Aqua;
            this.panel3.Dock = System.Windows.Forms.DockStyle.Right;
            this.panel3.Location = new System.Drawing.Point(166, 0);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(4, 70);
            this.panel3.TabIndex = 13;
            // 
            // HistoricalAnalysisForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.ClientSize = new System.Drawing.Size(1100, 700);
            this.Controls.Add(this.pnlStatistics);
            this.Controls.Add(this.chartHistorical);
            this.Controls.Add(this.pnlFilters);
            this.Controls.Add(this.lblTitle);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.MinimumSize = new System.Drawing.Size(900, 600);
            this.Name = "HistoricalAnalysisForm";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.RightToLeftLayout = true;
            this.Text = "التحليل التاريخي | نظام تحويل العملات";
            this.Load += new System.EventHandler(this.HistoricalAnalysisForm_Load);
            this.pnlFilters.ResumeLayout(false);
            this.pnlFilters.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chartHistorical)).EndInit();
            this.pnlDays.ResumeLayout(false);
            this.pnlMin.ResumeLayout(false);
            this.pnlMax.ResumeLayout(false);
            this.pnlAverage.ResumeLayout(false);
            this.pnlStatistics.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblFromDate;
        private System.Windows.Forms.DateTimePicker dtpFromDate;
        private System.Windows.Forms.ComboBox cmbCurrency;
        private System.Windows.Forms.Button btnShowChart;
        private System.Windows.Forms.Panel pnlFilters;
        private System.Windows.Forms.Label lblToDate;
        private System.Windows.Forms.DateTimePicker dtpToDate;
        private System.Windows.Forms.Label lblCurrency;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartHistorical;
        private System.Windows.Forms.Panel pnlDays;
        private System.Windows.Forms.Label lblDaysValue;
        private System.Windows.Forms.Label lblDaysTitle;
        private System.Windows.Forms.Panel pnlMin;
        private System.Windows.Forms.Label lblMinValue;
        private System.Windows.Forms.Label lblMinTitle;
        private System.Windows.Forms.Label lblDaysIcon;
        private System.Windows.Forms.Label lblMinIcon;
        private System.Windows.Forms.Panel pnlMax;
        private System.Windows.Forms.Label lblMaxValue;
        private System.Windows.Forms.Label lblMaxTitle;
        private System.Windows.Forms.Label lblMaxIcon;
        private System.Windows.Forms.Panel pnlAverage;
        private System.Windows.Forms.Label lblAverageValue;
        private System.Windows.Forms.Label lblAverageTitle;
        private System.Windows.Forms.Label lblAverageIcon;
        private System.Windows.Forms.Panel pnlStatistics;
        private System.Windows.Forms.Panel pnlConverterCardAccent;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Panel panel3;
    }
}