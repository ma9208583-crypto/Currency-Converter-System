namespace CurrencyConverterApp.Forms
{
    partial class MainForm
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
            this.pnlSidebar = new System.Windows.Forms.Panel();
            this.btnLogout = new System.Windows.Forms.Button();
            this.btnHistory = new System.Windows.Forms.Button();
            this.btnFavorites = new System.Windows.Forms.Button();
            this.btnConverter = new System.Windows.Forms.Button();
            this.btnRates = new System.Windows.Forms.Button();
            this.btnHome = new System.Windows.Forms.Button();
            this.pnlSidebarHeader = new System.Windows.Forms.Panel();
            this.btnToggleMenu = new System.Windows.Forms.Button();
            this.pnlTopHeader = new System.Windows.Forms.Panel();
            this.lblAppTitleEn = new System.Windows.Forms.Label();
            this.lblAppTitleAr = new System.Windows.Forms.Label();
            this.pnlTopAccent = new System.Windows.Forms.Panel();
            this.pnlContent = new System.Windows.Forms.Panel();
            this.pnlHome = new System.Windows.Forms.Panel();
            this.lblCardsSectionTitle = new System.Windows.Forms.Label();
            this.pnlWelcomeDivider = new System.Windows.Forms.Panel();
            this.lblWelcomeDescription = new System.Windows.Forms.Label();
            this.lblWelcomeTitle = new System.Windows.Forms.Label();
            this.pnlFavoritesCard = new System.Windows.Forms.Panel();
            this.pnlFavoritesCardAccent = new System.Windows.Forms.Panel();
            this.lblConverterCardAction = new System.Windows.Forms.Label();
            this.lblFavoritesCardDescription = new System.Windows.Forms.Label();
            this.lblFavoritesCardTitle = new System.Windows.Forms.Label();
            this.lblFavoritesCardIcon = new System.Windows.Forms.Label();
            this.pnlHistoryCard = new System.Windows.Forms.Panel();
            this.pnlHistoryCardAccent = new System.Windows.Forms.Panel();
            this.lblHistoryCardAction = new System.Windows.Forms.Label();
            this.lblHistoryCardDescription = new System.Windows.Forms.Label();
            this.lblHistoryCardTitle = new System.Windows.Forms.Label();
            this.lblHistoryCardIcon = new System.Windows.Forms.Label();
            this.pnlRatesCard = new System.Windows.Forms.Panel();
            this.pnlRatesCardAccent = new System.Windows.Forms.Panel();
            this.lblRatesCardAction = new System.Windows.Forms.Label();
            this.lblRatesCardDescription = new System.Windows.Forms.Label();
            this.lblRatesCardTitle = new System.Windows.Forms.Label();
            this.lblRatesCardIcon = new System.Windows.Forms.Label();
            this.pnlConverterCard = new System.Windows.Forms.Panel();
            this.pnlConverterCardAccent = new System.Windows.Forms.Panel();
            this.lblConverterCardDescription = new System.Windows.Forms.Label();
            this.lblConverterCardTitle = new System.Windows.Forms.Label();
            this.lblFavoritesCardAction = new System.Windows.Forms.Label();
            this.lblConverterCardIcon = new System.Windows.Forms.Label();
            this.pnlSidebar.SuspendLayout();
            this.pnlSidebarHeader.SuspendLayout();
            this.pnlTopHeader.SuspendLayout();
            this.pnlContent.SuspendLayout();
            this.pnlHome.SuspendLayout();
            this.pnlFavoritesCard.SuspendLayout();
            this.pnlHistoryCard.SuspendLayout();
            this.pnlRatesCard.SuspendLayout();
            this.pnlConverterCard.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlSidebar
            // 
            this.pnlSidebar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(36)))));
            this.pnlSidebar.Controls.Add(this.btnLogout);
            this.pnlSidebar.Controls.Add(this.btnHistory);
            this.pnlSidebar.Controls.Add(this.btnFavorites);
            this.pnlSidebar.Controls.Add(this.btnConverter);
            this.pnlSidebar.Controls.Add(this.btnRates);
            this.pnlSidebar.Controls.Add(this.btnHome);
            this.pnlSidebar.Controls.Add(this.pnlSidebarHeader);
            this.pnlSidebar.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlSidebar.Location = new System.Drawing.Point(0, 79);
            this.pnlSidebar.Name = "pnlSidebar";
            this.pnlSidebar.Size = new System.Drawing.Size(230, 632);
            this.pnlSidebar.TabIndex = 0;
            // 
            // btnLogout
            // 
            this.btnLogout.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLogout.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.btnLogout.FlatAppearance.BorderSize = 0;
            this.btnLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogout.Font = new System.Drawing.Font("Tahoma", 11F, System.Drawing.FontStyle.Bold);
            this.btnLogout.ForeColor = System.Drawing.Color.White;
            this.btnLogout.Location = new System.Drawing.Point(0, 582);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new System.Drawing.Size(230, 50);
            this.btnLogout.TabIndex = 1;
            this.btnLogout.Text = "↪  تسجيل الخروج";
            this.btnLogout.UseVisualStyleBackColor = true;
            // 
            // btnHistory
            // 
            this.btnHistory.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnHistory.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnHistory.FlatAppearance.BorderSize = 0;
            this.btnHistory.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnHistory.Font = new System.Drawing.Font("Tahoma", 11F, System.Drawing.FontStyle.Bold);
            this.btnHistory.ForeColor = System.Drawing.Color.White;
            this.btnHistory.Location = new System.Drawing.Point(0, 275);
            this.btnHistory.Name = "btnHistory";
            this.btnHistory.Size = new System.Drawing.Size(230, 50);
            this.btnHistory.TabIndex = 1;
            this.btnHistory.Text = "▥  التحليل التاريخي";
            this.btnHistory.UseVisualStyleBackColor = true;
            // 
            // btnFavorites
            // 
            this.btnFavorites.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnFavorites.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnFavorites.FlatAppearance.BorderSize = 0;
            this.btnFavorites.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnFavorites.Font = new System.Drawing.Font("Tahoma", 11F, System.Drawing.FontStyle.Bold);
            this.btnFavorites.ForeColor = System.Drawing.Color.White;
            this.btnFavorites.Location = new System.Drawing.Point(0, 225);
            this.btnFavorites.Name = "btnFavorites";
            this.btnFavorites.Size = new System.Drawing.Size(230, 50);
            this.btnFavorites.TabIndex = 1;
            this.btnFavorites.Text = "★  المفضلة";
            this.btnFavorites.UseVisualStyleBackColor = true;
            // 
            // btnConverter
            // 
            this.btnConverter.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnConverter.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnConverter.FlatAppearance.BorderSize = 0;
            this.btnConverter.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnConverter.Font = new System.Drawing.Font("Tahoma", 11F, System.Drawing.FontStyle.Bold);
            this.btnConverter.ForeColor = System.Drawing.Color.White;
            this.btnConverter.Location = new System.Drawing.Point(0, 175);
            this.btnConverter.Name = "btnConverter";
            this.btnConverter.Size = new System.Drawing.Size(230, 50);
            this.btnConverter.TabIndex = 1;
            this.btnConverter.Text = "⇄  تحويل العملات";
            this.btnConverter.UseVisualStyleBackColor = true;
            // 
            // btnRates
            // 
            this.btnRates.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRates.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnRates.FlatAppearance.BorderSize = 0;
            this.btnRates.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRates.Font = new System.Drawing.Font("Tahoma", 11F, System.Drawing.FontStyle.Bold);
            this.btnRates.ForeColor = System.Drawing.Color.White;
            this.btnRates.Location = new System.Drawing.Point(0, 125);
            this.btnRates.Name = "btnRates";
            this.btnRates.Size = new System.Drawing.Size(230, 50);
            this.btnRates.TabIndex = 1;
            this.btnRates.Text = "▤  أسعار العملات";
            this.btnRates.UseVisualStyleBackColor = true;
            // 
            // btnHome
            // 
            this.btnHome.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnHome.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnHome.FlatAppearance.BorderSize = 0;
            this.btnHome.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnHome.Font = new System.Drawing.Font("Tahoma", 11F, System.Drawing.FontStyle.Bold);
            this.btnHome.ForeColor = System.Drawing.Color.White;
            this.btnHome.Location = new System.Drawing.Point(0, 75);
            this.btnHome.Name = "btnHome";
            this.btnHome.Size = new System.Drawing.Size(230, 50);
            this.btnHome.TabIndex = 1;
            this.btnHome.Text = "⌂  الرئيسية";
            this.btnHome.UseVisualStyleBackColor = true;
            // 
            // pnlSidebarHeader
            // 
            this.pnlSidebarHeader.Controls.Add(this.btnToggleMenu);
            this.pnlSidebarHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlSidebarHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlSidebarHeader.Name = "pnlSidebarHeader";
            this.pnlSidebarHeader.Size = new System.Drawing.Size(230, 75);
            this.pnlSidebarHeader.TabIndex = 0;
            // 
            // btnToggleMenu
            // 
            this.btnToggleMenu.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnToggleMenu.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnToggleMenu.FlatAppearance.BorderSize = 0;
            this.btnToggleMenu.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnToggleMenu.Font = new System.Drawing.Font("Tahoma", 15F, System.Drawing.FontStyle.Bold);
            this.btnToggleMenu.ForeColor = System.Drawing.Color.White;
            this.btnToggleMenu.Location = new System.Drawing.Point(0, 0);
            this.btnToggleMenu.Name = "btnToggleMenu";
            this.btnToggleMenu.Size = new System.Drawing.Size(230, 75);
            this.btnToggleMenu.TabIndex = 1;
            this.btnToggleMenu.Text = "☰ القائمة";
            this.btnToggleMenu.UseVisualStyleBackColor = true;
            this.btnToggleMenu.Click += new System.EventHandler(this.btnToggleMenu_Click);
            // 
            // pnlTopHeader
            // 
            this.pnlTopHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(36)))));
            this.pnlTopHeader.Controls.Add(this.lblAppTitleEn);
            this.pnlTopHeader.Controls.Add(this.lblAppTitleAr);
            this.pnlTopHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTopHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlTopHeader.Name = "pnlTopHeader";
            this.pnlTopHeader.Padding = new System.Windows.Forms.Padding(20);
            this.pnlTopHeader.Size = new System.Drawing.Size(1299, 75);
            this.pnlTopHeader.TabIndex = 1;
            // 
            // lblAppTitleEn
            // 
            this.lblAppTitleEn.AutoSize = true;
            this.lblAppTitleEn.BackColor = System.Drawing.Color.Transparent;
            this.lblAppTitleEn.Font = new System.Drawing.Font("Tahoma", 11F);
            this.lblAppTitleEn.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(197)))), ((int)(((byte)(197)))), ((int)(((byte)(204)))));
            this.lblAppTitleEn.Location = new System.Drawing.Point(580, 49);
            this.lblAppTitleEn.Name = "lblAppTitleEn";
            this.lblAppTitleEn.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.lblAppTitleEn.Size = new System.Drawing.Size(189, 18);
            this.lblAppTitleEn.TabIndex = 2;
            this.lblAppTitleEn.Text = "Currency Converter System";
            this.lblAppTitleEn.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblAppTitleAr
            // 
            this.lblAppTitleAr.AutoSize = true;
            this.lblAppTitleAr.BackColor = System.Drawing.Color.Transparent;
            this.lblAppTitleAr.Font = new System.Drawing.Font("Tahoma", 18F, System.Drawing.FontStyle.Bold);
            this.lblAppTitleAr.ForeColor = System.Drawing.Color.White;
            this.lblAppTitleAr.Location = new System.Drawing.Point(559, 8);
            this.lblAppTitleAr.Name = "lblAppTitleAr";
            this.lblAppTitleAr.Size = new System.Drawing.Size(233, 29);
            this.lblAppTitleAr.TabIndex = 3;
            this.lblAppTitleAr.Text = "نظام تحويل العملات";
            this.lblAppTitleAr.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnlTopAccent
            // 
            this.pnlTopAccent.BackColor = System.Drawing.Color.Aqua;
            this.pnlTopAccent.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTopAccent.Location = new System.Drawing.Point(0, 75);
            this.pnlTopAccent.Name = "pnlTopAccent";
            this.pnlTopAccent.Size = new System.Drawing.Size(1299, 4);
            this.pnlTopAccent.TabIndex = 2;
            // 
            // pnlContent
            // 
            this.pnlContent.Controls.Add(this.pnlHome);
            this.pnlContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlContent.Location = new System.Drawing.Point(230, 79);
            this.pnlContent.Name = "pnlContent";
            this.pnlContent.Padding = new System.Windows.Forms.Padding(20);
            this.pnlContent.Size = new System.Drawing.Size(1069, 632);
            this.pnlContent.TabIndex = 3;
            // 
            // pnlHome
            // 
            this.pnlHome.Controls.Add(this.lblCardsSectionTitle);
            this.pnlHome.Controls.Add(this.pnlWelcomeDivider);
            this.pnlHome.Controls.Add(this.lblWelcomeDescription);
            this.pnlHome.Controls.Add(this.lblWelcomeTitle);
            this.pnlHome.Controls.Add(this.pnlFavoritesCard);
            this.pnlHome.Controls.Add(this.pnlHistoryCard);
            this.pnlHome.Controls.Add(this.pnlRatesCard);
            this.pnlHome.Controls.Add(this.pnlConverterCard);
            this.pnlHome.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlHome.Location = new System.Drawing.Point(20, 20);
            this.pnlHome.Name = "pnlHome";
            this.pnlHome.Padding = new System.Windows.Forms.Padding(20);
            this.pnlHome.Size = new System.Drawing.Size(1029, 592);
            this.pnlHome.TabIndex = 3;
            // 
            // lblCardsSectionTitle
            // 
            this.lblCardsSectionTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblCardsSectionTitle.Font = new System.Drawing.Font("Tahoma", 14F, System.Drawing.FontStyle.Bold);
            this.lblCardsSectionTitle.ForeColor = System.Drawing.Color.Black;
            this.lblCardsSectionTitle.Location = new System.Drawing.Point(20, 132);
            this.lblCardsSectionTitle.Name = "lblCardsSectionTitle";
            this.lblCardsSectionTitle.Size = new System.Drawing.Size(989, 40);
            this.lblCardsSectionTitle.TabIndex = 0;
            this.lblCardsSectionTitle.Text = "الخدمات المتاحة";
            this.lblCardsSectionTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pnlWelcomeDivider
            // 
            this.pnlWelcomeDivider.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(224)))), ((int)(((byte)(230)))));
            this.pnlWelcomeDivider.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlWelcomeDivider.Location = new System.Drawing.Point(20, 130);
            this.pnlWelcomeDivider.Name = "pnlWelcomeDivider";
            this.pnlWelcomeDivider.Size = new System.Drawing.Size(989, 2);
            this.pnlWelcomeDivider.TabIndex = 2;
            // 
            // lblWelcomeDescription
            // 
            this.lblWelcomeDescription.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblWelcomeDescription.Font = new System.Drawing.Font("Tahoma", 11F);
            this.lblWelcomeDescription.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(70)))), ((int)(((byte)(70)))));
            this.lblWelcomeDescription.Location = new System.Drawing.Point(20, 70);
            this.lblWelcomeDescription.Name = "lblWelcomeDescription";
            this.lblWelcomeDescription.Size = new System.Drawing.Size(989, 60);
            this.lblWelcomeDescription.TabIndex = 0;
            this.lblWelcomeDescription.Text = "تطبيق لإدارة أسعار الصرف وتحويل العملات وتحليلها تاريخياً. قسم نظم المعلومات - جا" +
    "معة الأقصى - غزة.";
            this.lblWelcomeDescription.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblWelcomeTitle
            // 
            this.lblWelcomeTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblWelcomeTitle.Font = new System.Drawing.Font("Tahoma", 20F, System.Drawing.FontStyle.Bold);
            this.lblWelcomeTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(36)))));
            this.lblWelcomeTitle.Location = new System.Drawing.Point(20, 20);
            this.lblWelcomeTitle.Name = "lblWelcomeTitle";
            this.lblWelcomeTitle.Size = new System.Drawing.Size(989, 50);
            this.lblWelcomeTitle.TabIndex = 1;
            this.lblWelcomeTitle.Text = "مرحباً بك في نظام تحويل العملات";
            this.lblWelcomeTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pnlFavoritesCard
            // 
            this.pnlFavoritesCard.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlFavoritesCard.BackColor = System.Drawing.Color.White;
            this.pnlFavoritesCard.Controls.Add(this.pnlFavoritesCardAccent);
            this.pnlFavoritesCard.Controls.Add(this.lblConverterCardAction);
            this.pnlFavoritesCard.Controls.Add(this.lblFavoritesCardDescription);
            this.pnlFavoritesCard.Controls.Add(this.lblFavoritesCardTitle);
            this.pnlFavoritesCard.Controls.Add(this.lblFavoritesCardIcon);
            this.pnlFavoritesCard.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pnlFavoritesCard.Font = new System.Drawing.Font("Tahoma", 14F, System.Drawing.FontStyle.Bold);
            this.pnlFavoritesCard.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(36)))));
            this.pnlFavoritesCard.Location = new System.Drawing.Point(509, 389);
            this.pnlFavoritesCard.Name = "pnlFavoritesCard";
            this.pnlFavoritesCard.Padding = new System.Windows.Forms.Padding(15);
            this.pnlFavoritesCard.Size = new System.Drawing.Size(491, 193);
            this.pnlFavoritesCard.TabIndex = 1;
            // 
            // pnlFavoritesCardAccent
            // 
            this.pnlFavoritesCardAccent.BackColor = System.Drawing.Color.Aqua;
            this.pnlFavoritesCardAccent.Location = new System.Drawing.Point(485, -1);
            this.pnlFavoritesCardAccent.Name = "pnlFavoritesCardAccent";
            this.pnlFavoritesCardAccent.Size = new System.Drawing.Size(5, 193);
            this.pnlFavoritesCardAccent.TabIndex = 2;
            // 
            // lblConverterCardAction
            // 
            this.lblConverterCardAction.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblConverterCardAction.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Bold);
            this.lblConverterCardAction.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(150)))), ((int)(((byte)(136)))));
            this.lblConverterCardAction.Location = new System.Drawing.Point(15, 148);
            this.lblConverterCardAction.Name = "lblConverterCardAction";
            this.lblConverterCardAction.Size = new System.Drawing.Size(461, 30);
            this.lblConverterCardAction.TabIndex = 3;
            this.lblConverterCardAction.Text = "بدء التحويل ←";
            this.lblConverterCardAction.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblFavoritesCardDescription
            // 
            this.lblFavoritesCardDescription.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblFavoritesCardDescription.Font = new System.Drawing.Font("Tahoma", 10F);
            this.lblFavoritesCardDescription.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(70)))), ((int)(((byte)(70)))));
            this.lblFavoritesCardDescription.Location = new System.Drawing.Point(15, 100);
            this.lblFavoritesCardDescription.Name = "lblFavoritesCardDescription";
            this.lblFavoritesCardDescription.Size = new System.Drawing.Size(461, 55);
            this.lblFavoritesCardDescription.TabIndex = 0;
            this.lblFavoritesCardDescription.Text = "الوصول السريع إلى عملاتك المفضلة.";
            this.lblFavoritesCardDescription.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblFavoritesCardTitle
            // 
            this.lblFavoritesCardTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblFavoritesCardTitle.Location = new System.Drawing.Point(15, 60);
            this.lblFavoritesCardTitle.Name = "lblFavoritesCardTitle";
            this.lblFavoritesCardTitle.Size = new System.Drawing.Size(461, 40);
            this.lblFavoritesCardTitle.TabIndex = 0;
            this.lblFavoritesCardTitle.Text = "المفضلة";
            this.lblFavoritesCardTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblFavoritesCardIcon
            // 
            this.lblFavoritesCardIcon.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblFavoritesCardIcon.Font = new System.Drawing.Font("Tahoma", 20F, System.Drawing.FontStyle.Bold);
            this.lblFavoritesCardIcon.ForeColor = System.Drawing.Color.Red;
            this.lblFavoritesCardIcon.Location = new System.Drawing.Point(15, 15);
            this.lblFavoritesCardIcon.Name = "lblFavoritesCardIcon";
            this.lblFavoritesCardIcon.Size = new System.Drawing.Size(461, 45);
            this.lblFavoritesCardIcon.TabIndex = 1;
            this.lblFavoritesCardIcon.Text = "★";
            this.lblFavoritesCardIcon.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnlHistoryCard
            // 
            this.pnlHistoryCard.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlHistoryCard.BackColor = System.Drawing.Color.White;
            this.pnlHistoryCard.Controls.Add(this.pnlHistoryCardAccent);
            this.pnlHistoryCard.Controls.Add(this.lblHistoryCardAction);
            this.pnlHistoryCard.Controls.Add(this.lblHistoryCardDescription);
            this.pnlHistoryCard.Controls.Add(this.lblHistoryCardTitle);
            this.pnlHistoryCard.Controls.Add(this.lblHistoryCardIcon);
            this.pnlHistoryCard.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pnlHistoryCard.Font = new System.Drawing.Font("Tahoma", 14F, System.Drawing.FontStyle.Bold);
            this.pnlHistoryCard.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(36)))));
            this.pnlHistoryCard.Location = new System.Drawing.Point(7, 389);
            this.pnlHistoryCard.Name = "pnlHistoryCard";
            this.pnlHistoryCard.Padding = new System.Windows.Forms.Padding(15);
            this.pnlHistoryCard.Size = new System.Drawing.Size(491, 193);
            this.pnlHistoryCard.TabIndex = 1;
            // 
            // pnlHistoryCardAccent
            // 
            this.pnlHistoryCardAccent.BackColor = System.Drawing.Color.Aqua;
            this.pnlHistoryCardAccent.Location = new System.Drawing.Point(485, -1);
            this.pnlHistoryCardAccent.Name = "pnlHistoryCardAccent";
            this.pnlHistoryCardAccent.Size = new System.Drawing.Size(5, 193);
            this.pnlHistoryCardAccent.TabIndex = 2;
            // 
            // lblHistoryCardAction
            // 
            this.lblHistoryCardAction.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblHistoryCardAction.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Bold);
            this.lblHistoryCardAction.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(150)))), ((int)(((byte)(136)))));
            this.lblHistoryCardAction.Location = new System.Drawing.Point(15, 148);
            this.lblHistoryCardAction.Name = "lblHistoryCardAction";
            this.lblHistoryCardAction.Size = new System.Drawing.Size(461, 30);
            this.lblHistoryCardAction.TabIndex = 3;
            this.lblHistoryCardAction.Text = "عرض التحليل ←";
            this.lblHistoryCardAction.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblHistoryCardDescription
            // 
            this.lblHistoryCardDescription.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblHistoryCardDescription.Font = new System.Drawing.Font("Tahoma", 10F);
            this.lblHistoryCardDescription.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(70)))), ((int)(((byte)(70)))));
            this.lblHistoryCardDescription.Location = new System.Drawing.Point(15, 100);
            this.lblHistoryCardDescription.Name = "lblHistoryCardDescription";
            this.lblHistoryCardDescription.Size = new System.Drawing.Size(461, 55);
            this.lblHistoryCardDescription.TabIndex = 0;
            this.lblHistoryCardDescription.Text = "متابعة تغيرات أسعار العملات عبر الفترات الزمنية.";
            this.lblHistoryCardDescription.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblHistoryCardTitle
            // 
            this.lblHistoryCardTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblHistoryCardTitle.Location = new System.Drawing.Point(15, 60);
            this.lblHistoryCardTitle.Name = "lblHistoryCardTitle";
            this.lblHistoryCardTitle.Size = new System.Drawing.Size(461, 40);
            this.lblHistoryCardTitle.TabIndex = 0;
            this.lblHistoryCardTitle.Text = "التحليل التاريخي";
            this.lblHistoryCardTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblHistoryCardIcon
            // 
            this.lblHistoryCardIcon.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblHistoryCardIcon.Font = new System.Drawing.Font("Tahoma", 20F, System.Drawing.FontStyle.Bold);
            this.lblHistoryCardIcon.ForeColor = System.Drawing.Color.Red;
            this.lblHistoryCardIcon.Location = new System.Drawing.Point(15, 15);
            this.lblHistoryCardIcon.Name = "lblHistoryCardIcon";
            this.lblHistoryCardIcon.Size = new System.Drawing.Size(461, 45);
            this.lblHistoryCardIcon.TabIndex = 1;
            this.lblHistoryCardIcon.Text = "📈";
            this.lblHistoryCardIcon.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnlRatesCard
            // 
            this.pnlRatesCard.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlRatesCard.BackColor = System.Drawing.Color.White;
            this.pnlRatesCard.Controls.Add(this.pnlRatesCardAccent);
            this.pnlRatesCard.Controls.Add(this.lblRatesCardAction);
            this.pnlRatesCard.Controls.Add(this.lblRatesCardDescription);
            this.pnlRatesCard.Controls.Add(this.lblRatesCardTitle);
            this.pnlRatesCard.Controls.Add(this.lblRatesCardIcon);
            this.pnlRatesCard.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pnlRatesCard.Font = new System.Drawing.Font("Tahoma", 14F, System.Drawing.FontStyle.Bold);
            this.pnlRatesCard.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(36)))));
            this.pnlRatesCard.Location = new System.Drawing.Point(509, 180);
            this.pnlRatesCard.Name = "pnlRatesCard";
            this.pnlRatesCard.Padding = new System.Windows.Forms.Padding(15);
            this.pnlRatesCard.Size = new System.Drawing.Size(491, 193);
            this.pnlRatesCard.TabIndex = 1;
            // 
            // pnlRatesCardAccent
            // 
            this.pnlRatesCardAccent.BackColor = System.Drawing.Color.Aqua;
            this.pnlRatesCardAccent.Location = new System.Drawing.Point(485, -1);
            this.pnlRatesCardAccent.Name = "pnlRatesCardAccent";
            this.pnlRatesCardAccent.Size = new System.Drawing.Size(5, 193);
            this.pnlRatesCardAccent.TabIndex = 2;
            // 
            // lblRatesCardAction
            // 
            this.lblRatesCardAction.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblRatesCardAction.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Bold);
            this.lblRatesCardAction.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(150)))), ((int)(((byte)(136)))));
            this.lblRatesCardAction.ImageAlign = System.Drawing.ContentAlignment.BottomLeft;
            this.lblRatesCardAction.Location = new System.Drawing.Point(15, 148);
            this.lblRatesCardAction.Name = "lblRatesCardAction";
            this.lblRatesCardAction.Size = new System.Drawing.Size(461, 30);
            this.lblRatesCardAction.TabIndex = 3;
            this.lblRatesCardAction.Text = "عرض الأسعار ←";
            this.lblRatesCardAction.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblRatesCardDescription
            // 
            this.lblRatesCardDescription.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblRatesCardDescription.Font = new System.Drawing.Font("Tahoma", 10F);
            this.lblRatesCardDescription.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(70)))), ((int)(((byte)(70)))));
            this.lblRatesCardDescription.ImageAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.lblRatesCardDescription.Location = new System.Drawing.Point(15, 100);
            this.lblRatesCardDescription.Name = "lblRatesCardDescription";
            this.lblRatesCardDescription.Size = new System.Drawing.Size(461, 55);
            this.lblRatesCardDescription.TabIndex = 0;
            this.lblRatesCardDescription.Text = "عرض أسعار العملات اليومية مقابل الدولار الأمريكي.";
            this.lblRatesCardDescription.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblRatesCardTitle
            // 
            this.lblRatesCardTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblRatesCardTitle.Location = new System.Drawing.Point(15, 60);
            this.lblRatesCardTitle.Name = "lblRatesCardTitle";
            this.lblRatesCardTitle.Size = new System.Drawing.Size(461, 40);
            this.lblRatesCardTitle.TabIndex = 0;
            this.lblRatesCardTitle.Text = "أسعار العملات";
            this.lblRatesCardTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblRatesCardIcon
            // 
            this.lblRatesCardIcon.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblRatesCardIcon.Font = new System.Drawing.Font("Tahoma", 20F, System.Drawing.FontStyle.Bold);
            this.lblRatesCardIcon.ForeColor = System.Drawing.Color.Red;
            this.lblRatesCardIcon.Location = new System.Drawing.Point(15, 15);
            this.lblRatesCardIcon.Name = "lblRatesCardIcon";
            this.lblRatesCardIcon.Size = new System.Drawing.Size(461, 45);
            this.lblRatesCardIcon.TabIndex = 1;
            this.lblRatesCardIcon.Text = "💰";
            this.lblRatesCardIcon.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnlConverterCard
            // 
            this.pnlConverterCard.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlConverterCard.BackColor = System.Drawing.Color.White;
            this.pnlConverterCard.Controls.Add(this.pnlConverterCardAccent);
            this.pnlConverterCard.Controls.Add(this.lblConverterCardDescription);
            this.pnlConverterCard.Controls.Add(this.lblConverterCardTitle);
            this.pnlConverterCard.Controls.Add(this.lblFavoritesCardAction);
            this.pnlConverterCard.Controls.Add(this.lblConverterCardIcon);
            this.pnlConverterCard.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pnlConverterCard.Font = new System.Drawing.Font("Tahoma", 14F, System.Drawing.FontStyle.Bold);
            this.pnlConverterCard.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(36)))));
            this.pnlConverterCard.Location = new System.Drawing.Point(7, 180);
            this.pnlConverterCard.Name = "pnlConverterCard";
            this.pnlConverterCard.Padding = new System.Windows.Forms.Padding(15);
            this.pnlConverterCard.Size = new System.Drawing.Size(491, 193);
            this.pnlConverterCard.TabIndex = 1;
            // 
            // pnlConverterCardAccent
            // 
            this.pnlConverterCardAccent.BackColor = System.Drawing.Color.Aqua;
            this.pnlConverterCardAccent.Location = new System.Drawing.Point(485, -1);
            this.pnlConverterCardAccent.Name = "pnlConverterCardAccent";
            this.pnlConverterCardAccent.Size = new System.Drawing.Size(5, 193);
            this.pnlConverterCardAccent.TabIndex = 2;
            // 
            // lblConverterCardDescription
            // 
            this.lblConverterCardDescription.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblConverterCardDescription.Font = new System.Drawing.Font("Tahoma", 10F);
            this.lblConverterCardDescription.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(70)))), ((int)(((byte)(70)))));
            this.lblConverterCardDescription.Location = new System.Drawing.Point(15, 100);
            this.lblConverterCardDescription.Name = "lblConverterCardDescription";
            this.lblConverterCardDescription.Size = new System.Drawing.Size(461, 55);
            this.lblConverterCardDescription.TabIndex = 0;
            this.lblConverterCardDescription.Text = "تحويل المبالغ بين العملات بسهولة وسرعة.";
            this.lblConverterCardDescription.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblConverterCardTitle
            // 
            this.lblConverterCardTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblConverterCardTitle.Location = new System.Drawing.Point(15, 60);
            this.lblConverterCardTitle.Name = "lblConverterCardTitle";
            this.lblConverterCardTitle.Size = new System.Drawing.Size(461, 40);
            this.lblConverterCardTitle.TabIndex = 0;
            this.lblConverterCardTitle.Text = "تحويل العملات";
            this.lblConverterCardTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblFavoritesCardAction
            // 
            this.lblFavoritesCardAction.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblFavoritesCardAction.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Bold);
            this.lblFavoritesCardAction.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(150)))), ((int)(((byte)(136)))));
            this.lblFavoritesCardAction.Location = new System.Drawing.Point(15, 148);
            this.lblFavoritesCardAction.Name = "lblFavoritesCardAction";
            this.lblFavoritesCardAction.Size = new System.Drawing.Size(461, 30);
            this.lblFavoritesCardAction.TabIndex = 3;
            this.lblFavoritesCardAction.Text = "عرض المفضلة ←";
            this.lblFavoritesCardAction.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblConverterCardIcon
            // 
            this.lblConverterCardIcon.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblConverterCardIcon.Font = new System.Drawing.Font("Tahoma", 20F, System.Drawing.FontStyle.Bold);
            this.lblConverterCardIcon.ForeColor = System.Drawing.Color.Red;
            this.lblConverterCardIcon.Location = new System.Drawing.Point(15, 15);
            this.lblConverterCardIcon.Name = "lblConverterCardIcon";
            this.lblConverterCardIcon.Size = new System.Drawing.Size(461, 45);
            this.lblConverterCardIcon.TabIndex = 1;
            this.lblConverterCardIcon.Text = "⇄";
            this.lblConverterCardIcon.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.ClientSize = new System.Drawing.Size(1299, 711);
            this.Controls.Add(this.pnlContent);
            this.Controls.Add(this.pnlSidebar);
            this.Controls.Add(this.pnlTopAccent);
            this.Controls.Add(this.pnlTopHeader);
            this.Font = new System.Drawing.Font("Tahoma", 10F);
            this.Margin = new System.Windows.Forms.Padding(4);
            this.MaximumSize = new System.Drawing.Size(1400, 900);
            this.MinimumSize = new System.Drawing.Size(1315, 726);
            this.Name = "MainForm";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.RightToLeftLayout = true;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "نظام تحويل العملات | Currency Converter Application";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.pnlSidebar.ResumeLayout(false);
            this.pnlSidebarHeader.ResumeLayout(false);
            this.pnlTopHeader.ResumeLayout(false);
            this.pnlTopHeader.PerformLayout();
            this.pnlContent.ResumeLayout(false);
            this.pnlHome.ResumeLayout(false);
            this.pnlFavoritesCard.ResumeLayout(false);
            this.pnlHistoryCard.ResumeLayout(false);
            this.pnlRatesCard.ResumeLayout(false);
            this.pnlConverterCard.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlSidebar;
        private System.Windows.Forms.Panel pnlSidebarHeader;
        private System.Windows.Forms.Button btnToggleMenu;
        private System.Windows.Forms.Button btnHome;
        private System.Windows.Forms.Button btnRates;
        private System.Windows.Forms.Button btnLogout;
        private System.Windows.Forms.Button btnHistory;
        private System.Windows.Forms.Button btnFavorites;
        private System.Windows.Forms.Button btnConverter;
        private System.Windows.Forms.Panel pnlTopHeader;
        private System.Windows.Forms.Panel pnlTopAccent;
        private System.Windows.Forms.Panel pnlContent;
        private System.Windows.Forms.Panel pnlConverterCard;
        private System.Windows.Forms.Panel pnlConverterCardAccent;
        private System.Windows.Forms.Label lblConverterCardIcon;
        private System.Windows.Forms.Label lblConverterCardDescription;
        private System.Windows.Forms.Label lblConverterCardTitle;
        private System.Windows.Forms.Panel pnlHistoryCard;
        private System.Windows.Forms.Panel pnlFavoritesCardAccent;
        private System.Windows.Forms.Label lblHistoryCardIcon;
        private System.Windows.Forms.Label lblHistoryCardDescription;
        private System.Windows.Forms.Label lblHistoryCardTitle;
        private System.Windows.Forms.Panel pnlFavoritesCard;
        private System.Windows.Forms.Panel pnlHistoryCardAccent;
        private System.Windows.Forms.Label lblFavoritesCardIcon;
        private System.Windows.Forms.Label lblFavoritesCardDescription;
        private System.Windows.Forms.Label lblFavoritesCardTitle;
        private System.Windows.Forms.Label lblFavoritesCardAction;
        private System.Windows.Forms.Label lblHistoryCardAction;
        private System.Windows.Forms.Label lblConverterCardAction;
        private System.Windows.Forms.Label lblCardsSectionTitle;
        private System.Windows.Forms.Panel pnlHome;
        private System.Windows.Forms.Label lblWelcomeDescription;
        private System.Windows.Forms.Panel pnlRatesCard;
        private System.Windows.Forms.Panel pnlRatesCardAccent;
        private System.Windows.Forms.Label lblRatesCardAction;
        private System.Windows.Forms.Label lblRatesCardDescription;
        private System.Windows.Forms.Label lblRatesCardTitle;
        private System.Windows.Forms.Label lblRatesCardIcon;
        private System.Windows.Forms.Label lblWelcomeTitle;
        private System.Windows.Forms.Panel pnlWelcomeDivider;
        private System.Windows.Forms.Label lblAppTitleEn;
        private System.Windows.Forms.Label lblAppTitleAr;
    }
}