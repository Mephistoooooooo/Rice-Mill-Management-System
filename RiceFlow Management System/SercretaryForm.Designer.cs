using System.Windows.Forms.DataVisualization.Charting;

namespace RiceFlow_Management_System
{
    partial class SecretaryForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(SecretaryForm));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            this.pnlTitleBar = new System.Windows.Forms.Panel();
            this.lblTitleBar = new System.Windows.Forms.Label();
            this.btnMinimize = new System.Windows.Forms.Button();
            this.btnMaximize = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            this.pnlSidebar = new System.Windows.Forms.Panel();
            this.pnlLogo = new System.Windows.Forms.Panel();
            this.picsideLogo = new System.Windows.Forms.PictureBox();
            this.lblBrandName = new System.Windows.Forms.Label();
            this.lblBrandTag = new System.Windows.Forms.Label();
            this.btnDashboard = new System.Windows.Forms.Button();
            this.btnPOS = new System.Windows.Forms.Button();
            this.btnCustomers = new System.Windows.Forms.Button();
            this.btnReports = new System.Windows.Forms.Button();
            this.btnCheckInventory = new System.Windows.Forms.Button();
            this.btnTransactionLogs = new System.Windows.Forms.Button();
            this.pnlUserInfo = new System.Windows.Forms.Panel();
            this.lblUsername = new System.Windows.Forms.Label();
            this.lblRole = new System.Windows.Forms.Label();
            this.btnLogout = new System.Windows.Forms.Button();
            this.pnlTopBar = new System.Windows.Forms.Panel();
            this.lblPageTitle = new System.Windows.Forms.Label();
            this.lblPageSubtitle = new System.Windows.Forms.Label();
            this.pnlClock = new System.Windows.Forms.Panel();
            this.lblDateTime = new System.Windows.Forms.Label();
            this.pnlLogoutConfirm = new System.Windows.Forms.Panel();
            this.lblLogoutMsg = new System.Windows.Forms.Label();
            this.btnLogoutYes = new System.Windows.Forms.Button();
            this.btnLogoutNo = new System.Windows.Forms.Button();
            this.pnlDashboard = new System.Windows.Forms.Panel();
            this.pnlCard1 = new System.Windows.Forms.Panel();
            this.lblCard1Label = new System.Windows.Forms.Label();
            this.lblCard1Value = new System.Windows.Forms.Label();
            this.pnlCard2 = new System.Windows.Forms.Panel();
            this.lblCard2Label = new System.Windows.Forms.Label();
            this.lblCard2Value = new System.Windows.Forms.Label();
            this.pnlCard3 = new System.Windows.Forms.Panel();
            this.lblCard3Label = new System.Windows.Forms.Label();
            this.lblCard3Value = new System.Windows.Forms.Label();
            this.pnlCard4 = new System.Windows.Forms.Panel();
            this.lblCard4Label = new System.Windows.Forms.Label();
            this.lblCard4Value = new System.Windows.Forms.Label();
            this.pnlLowStock = new System.Windows.Forms.Panel();
            this.lblLowStockTitle = new System.Windows.Forms.Label();
            this.lblLowStockSub = new System.Windows.Forms.Label();
            this.dgvLowStock = new System.Windows.Forms.DataGridView();
            this.pnlRecentTrans = new System.Windows.Forms.Panel();
            this.lblRecentTransTitle = new System.Windows.Forms.Label();
            this.lblRecentTransSub = new System.Windows.Forms.Label();
            this.dgvRecentTrans = new System.Windows.Forms.DataGridView();
            this.pnlPOS = new System.Windows.Forms.Panel();
            this.pnlPOSTop = new System.Windows.Forms.Panel();
            this.btnNewSale = new System.Windows.Forms.Button();
            this.lblSalesToday = new System.Windows.Forms.Label();
            this.lblSalesCount = new System.Windows.Forms.Label();
            this.pnlPOSGrid = new System.Windows.Forms.Panel();
            this.dgvSalesHistory = new System.Windows.Forms.DataGridView();
            this.pnlAddSale = new System.Windows.Forms.Panel();
            this.lblAddSaleTitle = new System.Windows.Forms.Label();
            this.lblSaleBuyer = new System.Windows.Forms.Label();
            this.txtSaleBuyer = new System.Windows.Forms.TextBox();
            this.lblSaleProduct = new System.Windows.Forms.Label();
            this.cmbSaleProduct = new System.Windows.Forms.ComboBox();
            this.lblSaleQty = new System.Windows.Forms.Label();
            this.txtSaleQty = new System.Windows.Forms.TextBox();
            this.lblSalePriceLabel = new System.Windows.Forms.Label();
            this.txtSalePrice = new System.Windows.Forms.TextBox();
            this.lblAvailableStock = new System.Windows.Forms.Label();
            this.lblSaleTotal = new System.Windows.Forms.Label();
            this.btnSaveSale = new System.Windows.Forms.Button();
            this.btnCancelSale = new System.Windows.Forms.Button();
            this.pnlCustomers = new System.Windows.Forms.Panel();
            this.pnlCustomersTop = new System.Windows.Forms.Panel();
            this.lblCustomerCount = new System.Windows.Forms.Label();
            this.pnlCustomersGrid = new System.Windows.Forms.Panel();
            this.dgvCustomers = new System.Windows.Forms.DataGridView();
            this.pnlReports = new System.Windows.Forms.Panel();
            this.pnlReportsTop = new System.Windows.Forms.Panel();
            this.lblReportsTitle = new System.Windows.Forms.Label();
            this.btnPrintReport = new System.Windows.Forms.Button();
            this.pnlReportsGrid = new System.Windows.Forms.Panel();
            this.dgvReports = new System.Windows.Forms.DataGridView();
            this.pnlSalesBarChart = new System.Windows.Forms.Panel();
            this.lblSalesBarChartTitle = new System.Windows.Forms.Label();
            this.pnlSalesBarChartScroll = new System.Windows.Forms.Panel();
            this.chartSalesPerProduct = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.pnlCheckInventory = new System.Windows.Forms.Panel();
            this.pnlCheckInvTop = new System.Windows.Forms.Panel();
            this.lblInventoryCount = new System.Windows.Forms.Label();
            this.pnlCheckInvGrid = new System.Windows.Forms.Panel();
            this.dgvCheckInventory = new System.Windows.Forms.DataGridView();
            this.pnlTransactionLogs = new System.Windows.Forms.Panel();
            this.lblTransactionLogsTitle = new System.Windows.Forms.Label();
            this.lblTransactionCount = new System.Windows.Forms.Label();
            this.dgvTransactionLogs = new System.Windows.Forms.DataGridView();
            this.clockTimer = new System.Windows.Forms.Timer(this.components);
            this.pnlTitleBar.SuspendLayout();
            this.pnlSidebar.SuspendLayout();
            this.pnlLogo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picsideLogo)).BeginInit();
            this.pnlUserInfo.SuspendLayout();
            this.pnlTopBar.SuspendLayout();
            this.pnlClock.SuspendLayout();
            this.pnlLogoutConfirm.SuspendLayout();
            this.pnlDashboard.SuspendLayout();
            this.pnlCard1.SuspendLayout();
            this.pnlCard2.SuspendLayout();
            this.pnlCard3.SuspendLayout();
            this.pnlCard4.SuspendLayout();
            this.pnlLowStock.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLowStock)).BeginInit();
            this.pnlRecentTrans.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRecentTrans)).BeginInit();
            this.pnlPOS.SuspendLayout();
            this.pnlPOSTop.SuspendLayout();
            this.pnlPOSGrid.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSalesHistory)).BeginInit();
            this.pnlAddSale.SuspendLayout();
            this.pnlCustomers.SuspendLayout();
            this.pnlCustomersTop.SuspendLayout();
            this.pnlCustomersGrid.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCustomers)).BeginInit();
            this.pnlReports.SuspendLayout();
            this.pnlReportsTop.SuspendLayout();
            this.pnlReportsGrid.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvReports)).BeginInit();
            this.pnlSalesBarChart.SuspendLayout();
            this.pnlSalesBarChartScroll.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chartSalesPerProduct)).BeginInit();
            this.pnlCheckInventory.SuspendLayout();
            this.pnlCheckInvTop.SuspendLayout();
            this.pnlCheckInvGrid.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCheckInventory)).BeginInit();
            this.pnlTransactionLogs.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTransactionLogs)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlTitleBar
            // 
            this.pnlTitleBar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(29)))), ((int)(((byte)(39)))));
            this.pnlTitleBar.Controls.Add(this.lblTitleBar);
            this.pnlTitleBar.Controls.Add(this.btnMinimize);
            this.pnlTitleBar.Controls.Add(this.btnMaximize);
            this.pnlTitleBar.Controls.Add(this.btnClose);
            this.pnlTitleBar.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTitleBar.Location = new System.Drawing.Point(0, 0);
            this.pnlTitleBar.Name = "pnlTitleBar";
            this.pnlTitleBar.Size = new System.Drawing.Size(1084, 35);
            this.pnlTitleBar.TabIndex = 0;
            this.pnlTitleBar.MouseDown += new System.Windows.Forms.MouseEventHandler(this.pnlTitleBar_MouseDown);
            this.pnlTitleBar.MouseMove += new System.Windows.Forms.MouseEventHandler(this.pnlTitleBar_MouseMove);
            // 
            // lblTitleBar
            // 
            this.lblTitleBar.AutoSize = true;
            this.lblTitleBar.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(143)))), ((int)(((byte)(168)))));
            this.lblTitleBar.Location = new System.Drawing.Point(10, 10);
            this.lblTitleBar.Name = "lblTitleBar";
            this.lblTitleBar.Size = new System.Drawing.Size(309, 15);
            this.lblTitleBar.TabIndex = 0;
            this.lblTitleBar.Text = "RiceFlow: Integrated POS and Stock Management System";
            // 
            // btnMinimize
            // 
            this.btnMinimize.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnMinimize.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnMinimize.FlatAppearance.BorderSize = 0;
            this.btnMinimize.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMinimize.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(143)))), ((int)(((byte)(168)))));
            this.btnMinimize.Location = new System.Drawing.Point(984, 0);
            this.btnMinimize.Name = "btnMinimize";
            this.btnMinimize.Size = new System.Drawing.Size(32, 35);
            this.btnMinimize.TabIndex = 1;
            this.btnMinimize.Text = "─";
            this.btnMinimize.Click += new System.EventHandler(this.btnMinimize_Click);
            // 
            // btnMaximize
            // 
            this.btnMaximize.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnMaximize.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnMaximize.FlatAppearance.BorderSize = 0;
            this.btnMaximize.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMaximize.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(143)))), ((int)(((byte)(168)))));
            this.btnMaximize.Location = new System.Drawing.Point(1016, 0);
            this.btnMaximize.Name = "btnMaximize";
            this.btnMaximize.Size = new System.Drawing.Size(32, 35);
            this.btnMaximize.TabIndex = 2;
            this.btnMaximize.Text = "🗖";
            this.btnMaximize.Click += new System.EventHandler(this.btnMaximize_Click);
            // 
            // btnClose
            // 
            this.btnClose.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnClose.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnClose.FlatAppearance.BorderSize = 0;
            this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClose.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(143)))), ((int)(((byte)(168)))));
            this.btnClose.Location = new System.Drawing.Point(1048, 0);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(32, 35);
            this.btnClose.TabIndex = 3;
            this.btnClose.Text = "✕";
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // pnlSidebar
            // 
            this.pnlSidebar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(29)))), ((int)(((byte)(39)))));
            this.pnlSidebar.Controls.Add(this.pnlLogo);
            this.pnlSidebar.Controls.Add(this.btnDashboard);
            this.pnlSidebar.Controls.Add(this.btnPOS);
            this.pnlSidebar.Controls.Add(this.btnCustomers);
            this.pnlSidebar.Controls.Add(this.btnReports);
            this.pnlSidebar.Controls.Add(this.btnCheckInventory);
            this.pnlSidebar.Controls.Add(this.btnTransactionLogs);
            this.pnlSidebar.Controls.Add(this.pnlUserInfo);
            this.pnlSidebar.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlSidebar.Location = new System.Drawing.Point(0, 35);
            this.pnlSidebar.Name = "pnlSidebar";
            this.pnlSidebar.Size = new System.Drawing.Size(220, 586);
            this.pnlSidebar.TabIndex = 1;
            // 
            // pnlLogo
            // 
            this.pnlLogo.Controls.Add(this.picsideLogo);
            this.pnlLogo.Controls.Add(this.lblBrandName);
            this.pnlLogo.Controls.Add(this.lblBrandTag);
            this.pnlLogo.Location = new System.Drawing.Point(0, 0);
            this.pnlLogo.Name = "pnlLogo";
            this.pnlLogo.Size = new System.Drawing.Size(220, 68);
            this.pnlLogo.TabIndex = 0;
            // 
            // picsideLogo
            // 
            this.picsideLogo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(29)))), ((int)(((byte)(39)))));
            this.picsideLogo.Image = ((System.Drawing.Image)(resources.GetObject("picsideLogo.Image")));
            this.picsideLogo.Location = new System.Drawing.Point(12, 16);
            this.picsideLogo.Name = "picsideLogo";
            this.picsideLogo.Size = new System.Drawing.Size(36, 36);
            this.picsideLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picsideLogo.TabIndex = 0;
            this.picsideLogo.TabStop = false;
            // 
            // lblBrandName
            // 
            this.lblBrandName.AutoSize = true;
            this.lblBrandName.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold);
            this.lblBrandName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(200)))), ((int)(((byte)(66)))));
            this.lblBrandName.Location = new System.Drawing.Point(56, 18);
            this.lblBrandName.Name = "lblBrandName";
            this.lblBrandName.Size = new System.Drawing.Size(71, 20);
            this.lblBrandName.TabIndex = 1;
            this.lblBrandName.Text = "RiceFlow";
            // 
            // lblBrandTag
            // 
            this.lblBrandTag.AutoSize = true;
            this.lblBrandTag.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblBrandTag.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(143)))), ((int)(((byte)(168)))));
            this.lblBrandTag.Location = new System.Drawing.Point(56, 40);
            this.lblBrandTag.Name = "lblBrandTag";
            this.lblBrandTag.Size = new System.Drawing.Size(59, 13);
            this.lblBrandTag.TabIndex = 2;
            this.lblBrandTag.Text = "RFMS v1.0";
            // 
            // btnDashboard
            // 
            this.btnDashboard.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDashboard.FlatAppearance.BorderSize = 0;
            this.btnDashboard.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDashboard.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnDashboard.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(143)))), ((int)(((byte)(168)))));
            this.btnDashboard.Location = new System.Drawing.Point(0, 82);
            this.btnDashboard.Name = "btnDashboard";
            this.btnDashboard.Padding = new System.Windows.Forms.Padding(15, 0, 0, 0);
            this.btnDashboard.Size = new System.Drawing.Size(220, 42);
            this.btnDashboard.TabIndex = 1;
            this.btnDashboard.Text = "📊  Dashboard";
            this.btnDashboard.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnDashboard.Click += new System.EventHandler(this.btnDashboard_Click);
            // 
            // btnPOS
            // 
            this.btnPOS.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnPOS.FlatAppearance.BorderSize = 0;
            this.btnPOS.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPOS.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnPOS.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(143)))), ((int)(((byte)(168)))));
            this.btnPOS.Location = new System.Drawing.Point(0, 124);
            this.btnPOS.Name = "btnPOS";
            this.btnPOS.Padding = new System.Windows.Forms.Padding(15, 0, 0, 0);
            this.btnPOS.Size = new System.Drawing.Size(220, 42);
            this.btnPOS.TabIndex = 2;
            this.btnPOS.Text = "🛒  POS / Sales";
            this.btnPOS.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnPOS.Click += new System.EventHandler(this.btnPOS_Click);
            // 
            // btnCustomers
            // 
            this.btnCustomers.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCustomers.FlatAppearance.BorderSize = 0;
            this.btnCustomers.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCustomers.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnCustomers.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(143)))), ((int)(((byte)(168)))));
            this.btnCustomers.Location = new System.Drawing.Point(0, 166);
            this.btnCustomers.Name = "btnCustomers";
            this.btnCustomers.Padding = new System.Windows.Forms.Padding(15, 0, 0, 0);
            this.btnCustomers.Size = new System.Drawing.Size(220, 42);
            this.btnCustomers.TabIndex = 3;
            this.btnCustomers.Text = "👥  Customers";
            this.btnCustomers.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnCustomers.Click += new System.EventHandler(this.btnCustomers_Click);
            // 
            // btnReports
            // 
            this.btnReports.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnReports.FlatAppearance.BorderSize = 0;
            this.btnReports.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReports.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnReports.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(143)))), ((int)(((byte)(168)))));
            this.btnReports.Location = new System.Drawing.Point(0, 208);
            this.btnReports.Name = "btnReports";
            this.btnReports.Padding = new System.Windows.Forms.Padding(15, 0, 0, 0);
            this.btnReports.Size = new System.Drawing.Size(220, 42);
            this.btnReports.TabIndex = 4;
            this.btnReports.Text = "📄  Reports";
            this.btnReports.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnReports.Click += new System.EventHandler(this.btnReports_Click);
            // 
            // btnCheckInventory
            // 
            this.btnCheckInventory.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCheckInventory.FlatAppearance.BorderSize = 0;
            this.btnCheckInventory.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCheckInventory.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnCheckInventory.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(143)))), ((int)(((byte)(168)))));
            this.btnCheckInventory.Location = new System.Drawing.Point(0, 250);
            this.btnCheckInventory.Name = "btnCheckInventory";
            this.btnCheckInventory.Padding = new System.Windows.Forms.Padding(15, 0, 0, 0);
            this.btnCheckInventory.Size = new System.Drawing.Size(220, 42);
            this.btnCheckInventory.TabIndex = 5;
            this.btnCheckInventory.Text = "🔍  Check Inventory";
            this.btnCheckInventory.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnCheckInventory.Click += new System.EventHandler(this.btnCheckInventory_Click);
            // 
            // btnTransactionLogs
            // 
            this.btnTransactionLogs.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTransactionLogs.FlatAppearance.BorderSize = 0;
            this.btnTransactionLogs.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTransactionLogs.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnTransactionLogs.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(143)))), ((int)(((byte)(168)))));
            this.btnTransactionLogs.Location = new System.Drawing.Point(0, 292);
            this.btnTransactionLogs.Name = "btnTransactionLogs";
            this.btnTransactionLogs.Padding = new System.Windows.Forms.Padding(15, 0, 0, 0);
            this.btnTransactionLogs.Size = new System.Drawing.Size(220, 42);
            this.btnTransactionLogs.TabIndex = 6;
            this.btnTransactionLogs.Text = "📋  Transaction Logs";
            this.btnTransactionLogs.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnTransactionLogs.Click += new System.EventHandler(this.btnTransactionLogs_Click);
            // 
            // pnlUserInfo
            // 
            this.pnlUserInfo.Controls.Add(this.lblUsername);
            this.pnlUserInfo.Controls.Add(this.lblRole);
            this.pnlUserInfo.Controls.Add(this.btnLogout);
            this.pnlUserInfo.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlUserInfo.Location = new System.Drawing.Point(0, 506);
            this.pnlUserInfo.Name = "pnlUserInfo";
            this.pnlUserInfo.Size = new System.Drawing.Size(220, 80);
            this.pnlUserInfo.TabIndex = 7;
            // 
            // lblUsername
            // 
            this.lblUsername.AutoSize = true;
            this.lblUsername.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblUsername.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(234)))), ((int)(((byte)(240)))));
            this.lblUsername.Location = new System.Drawing.Point(12, 8);
            this.lblUsername.Name = "lblUsername";
            this.lblUsername.Size = new System.Drawing.Size(59, 15);
            this.lblUsername.TabIndex = 0;
            this.lblUsername.Text = "secretary";
            // 
            // lblRole
            // 
            this.lblRole.AutoSize = true;
            this.lblRole.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblRole.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(143)))), ((int)(((byte)(168)))));
            this.lblRole.Location = new System.Drawing.Point(12, 24);
            this.lblRole.Name = "lblRole";
            this.lblRole.Size = new System.Drawing.Size(53, 13);
            this.lblRole.TabIndex = 1;
            this.lblRole.Text = "Secretary";
            // 
            // btnLogout
            // 
            this.btnLogout.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLogout.FlatAppearance.BorderSize = 0;
            this.btnLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogout.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(82)))), ((int)(((byte)(82)))));
            this.btnLogout.Location = new System.Drawing.Point(10, 48);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new System.Drawing.Size(180, 25);
            this.btnLogout.TabIndex = 2;
            this.btnLogout.Text = "⏻  Logout";
            this.btnLogout.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);
            // 
            // pnlTopBar
            // 
            this.pnlTopBar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(29)))), ((int)(((byte)(39)))));
            this.pnlTopBar.Controls.Add(this.lblPageTitle);
            this.pnlTopBar.Controls.Add(this.lblPageSubtitle);
            this.pnlTopBar.Controls.Add(this.pnlClock);
            this.pnlTopBar.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTopBar.Location = new System.Drawing.Point(220, 35);
            this.pnlTopBar.Name = "pnlTopBar";
            this.pnlTopBar.Size = new System.Drawing.Size(864, 54);
            this.pnlTopBar.TabIndex = 2;
            // 
            // lblPageTitle
            // 
            this.lblPageTitle.AutoSize = true;
            this.lblPageTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblPageTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(234)))), ((int)(((byte)(240)))));
            this.lblPageTitle.Location = new System.Drawing.Point(20, 8);
            this.lblPageTitle.Name = "lblPageTitle";
            this.lblPageTitle.Size = new System.Drawing.Size(93, 21);
            this.lblPageTitle.TabIndex = 0;
            this.lblPageTitle.Text = "Dashboard";
            // 
            // lblPageSubtitle
            // 
            this.lblPageSubtitle.AutoSize = true;
            this.lblPageSubtitle.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblPageSubtitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(143)))), ((int)(((byte)(168)))));
            this.lblPageSubtitle.Location = new System.Drawing.Point(21, 32);
            this.lblPageSubtitle.Name = "lblPageSubtitle";
            this.lblPageSubtitle.Size = new System.Drawing.Size(167, 13);
            this.lblPageSubtitle.TabIndex = 1;
            this.lblPageSubtitle.Text = "Overview of today\'s operations";
            // 
            // pnlClock
            // 
            this.pnlClock.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlClock.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(38)))), ((int)(((byte)(58)))));
            this.pnlClock.Controls.Add(this.lblDateTime);
            this.pnlClock.Location = new System.Drawing.Point(614, 9);
            this.pnlClock.Name = "pnlClock";
            this.pnlClock.Size = new System.Drawing.Size(230, 36);
            this.pnlClock.TabIndex = 2;
            // 
            // lblDateTime
            // 
            this.lblDateTime.AutoSize = true;
            this.lblDateTime.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(143)))), ((int)(((byte)(168)))));
            this.lblDateTime.Location = new System.Drawing.Point(10, 10);
            this.lblDateTime.Name = "lblDateTime";
            this.lblDateTime.Size = new System.Drawing.Size(17, 15);
            this.lblDateTime.TabIndex = 0;
            this.lblDateTime.Text = "--";
            // 
            // pnlLogoutConfirm
            // 
            this.pnlLogoutConfirm.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(38)))), ((int)(((byte)(58)))));
            this.pnlLogoutConfirm.Controls.Add(this.lblLogoutMsg);
            this.pnlLogoutConfirm.Controls.Add(this.btnLogoutYes);
            this.pnlLogoutConfirm.Controls.Add(this.btnLogoutNo);
            this.pnlLogoutConfirm.Location = new System.Drawing.Point(392, 235);
            this.pnlLogoutConfirm.Name = "pnlLogoutConfirm";
            this.pnlLogoutConfirm.Size = new System.Drawing.Size(300, 150);
            this.pnlLogoutConfirm.TabIndex = 9;
            this.pnlLogoutConfirm.Visible = false;
            // 
            // lblLogoutMsg
            // 
            this.lblLogoutMsg.AutoSize = true;
            this.lblLogoutMsg.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Italic);
            this.lblLogoutMsg.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(234)))), ((int)(((byte)(240)))));
            this.lblLogoutMsg.Location = new System.Drawing.Point(20, 35);
            this.lblLogoutMsg.Name = "lblLogoutMsg";
            this.lblLogoutMsg.Size = new System.Drawing.Size(217, 19);
            this.lblLogoutMsg.TabIndex = 0;
            this.lblLogoutMsg.Text = "Are you sure you want to logout?";
            // 
            // btnLogoutYes
            // 
            this.btnLogoutYes.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(82)))), ((int)(((byte)(82)))));
            this.btnLogoutYes.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLogoutYes.FlatAppearance.BorderSize = 0;
            this.btnLogoutYes.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogoutYes.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnLogoutYes.ForeColor = System.Drawing.Color.Black;
            this.btnLogoutYes.Location = new System.Drawing.Point(20, 95);
            this.btnLogoutYes.Name = "btnLogoutYes";
            this.btnLogoutYes.Size = new System.Drawing.Size(120, 32);
            this.btnLogoutYes.TabIndex = 1;
            this.btnLogoutYes.Text = "Yes, Logout";
            this.btnLogoutYes.UseVisualStyleBackColor = false;
            this.btnLogoutYes.Click += new System.EventHandler(this.btnLogoutYes_Click);
            // 
            // btnLogoutNo
            // 
            this.btnLogoutNo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(29)))), ((int)(((byte)(39)))));
            this.btnLogoutNo.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLogoutNo.FlatAppearance.BorderSize = 0;
            this.btnLogoutNo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogoutNo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(234)))), ((int)(((byte)(240)))));
            this.btnLogoutNo.Location = new System.Drawing.Point(160, 95);
            this.btnLogoutNo.Name = "btnLogoutNo";
            this.btnLogoutNo.Size = new System.Drawing.Size(100, 32);
            this.btnLogoutNo.TabIndex = 2;
            this.btnLogoutNo.Text = "Cancel";
            this.btnLogoutNo.UseVisualStyleBackColor = false;
            this.btnLogoutNo.Click += new System.EventHandler(this.btnLogoutNo_Click);
            // 
            // pnlDashboard
            // 
            this.pnlDashboard.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(17)))), ((int)(((byte)(23)))));
            this.pnlDashboard.Controls.Add(this.pnlCard1);
            this.pnlDashboard.Controls.Add(this.pnlCard2);
            this.pnlDashboard.Controls.Add(this.pnlCard3);
            this.pnlDashboard.Controls.Add(this.pnlCard4);
            this.pnlDashboard.Controls.Add(this.pnlLowStock);
            this.pnlDashboard.Controls.Add(this.pnlRecentTrans);
            this.pnlDashboard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlDashboard.Location = new System.Drawing.Point(220, 89);
            this.pnlDashboard.Name = "pnlDashboard";
            this.pnlDashboard.Size = new System.Drawing.Size(864, 532);
            this.pnlDashboard.TabIndex = 3;
            // 
            // pnlCard1
            // 
            this.pnlCard1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(29)))), ((int)(((byte)(39)))));
            this.pnlCard1.Controls.Add(this.lblCard1Label);
            this.pnlCard1.Controls.Add(this.lblCard1Value);
            this.pnlCard1.Location = new System.Drawing.Point(24, 20);
            this.pnlCard1.Name = "pnlCard1";
            this.pnlCard1.Size = new System.Drawing.Size(190, 100);
            this.pnlCard1.TabIndex = 0;
            // 
            // lblCard1Label
            // 
            this.lblCard1Label.AutoSize = true;
            this.lblCard1Label.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblCard1Label.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(143)))), ((int)(((byte)(168)))));
            this.lblCard1Label.Location = new System.Drawing.Point(12, 14);
            this.lblCard1Label.Name = "lblCard1Label";
            this.lblCard1Label.Size = new System.Drawing.Size(72, 13);
            this.lblCard1Label.TabIndex = 0;
            this.lblCard1Label.Text = "SALES TODAY";
            // 
            // lblCard1Value
            // 
            this.lblCard1Value.AutoSize = true;
            this.lblCard1Value.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblCard1Value.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(234)))), ((int)(((byte)(240)))));
            this.lblCard1Value.Location = new System.Drawing.Point(12, 38);
            this.lblCard1Value.Name = "lblCard1Value";
            this.lblCard1Value.Size = new System.Drawing.Size(43, 32);
            this.lblCard1Value.TabIndex = 1;
            this.lblCard1Value.Text = "₱0";
            // 
            // pnlCard2
            // 
            this.pnlCard2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(29)))), ((int)(((byte)(39)))));
            this.pnlCard2.Controls.Add(this.lblCard2Label);
            this.pnlCard2.Controls.Add(this.lblCard2Value);
            this.pnlCard2.Location = new System.Drawing.Point(234, 20);
            this.pnlCard2.Name = "pnlCard2";
            this.pnlCard2.Size = new System.Drawing.Size(190, 100);
            this.pnlCard2.TabIndex = 1;
            // 
            // lblCard2Label
            // 
            this.lblCard2Label.AutoSize = true;
            this.lblCard2Label.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblCard2Label.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(143)))), ((int)(((byte)(168)))));
            this.lblCard2Label.Location = new System.Drawing.Point(12, 14);
            this.lblCard2Label.Name = "lblCard2Label";
            this.lblCard2Label.Size = new System.Drawing.Size(85, 13);
            this.lblCard2Label.TabIndex = 0;
            this.lblCard2Label.Text = "ORDERS TODAY";
            // 
            // lblCard2Value
            // 
            this.lblCard2Value.AutoSize = true;
            this.lblCard2Value.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblCard2Value.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(234)))), ((int)(((byte)(240)))));
            this.lblCard2Value.Location = new System.Drawing.Point(12, 38);
            this.lblCard2Value.Name = "lblCard2Value";
            this.lblCard2Value.Size = new System.Drawing.Size(28, 32);
            this.lblCard2Value.TabIndex = 1;
            this.lblCard2Value.Text = "0";
            // 
            // pnlCard3
            // 
            this.pnlCard3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(29)))), ((int)(((byte)(39)))));
            this.pnlCard3.Controls.Add(this.lblCard3Label);
            this.pnlCard3.Controls.Add(this.lblCard3Value);
            this.pnlCard3.Location = new System.Drawing.Point(444, 20);
            this.pnlCard3.Name = "pnlCard3";
            this.pnlCard3.Size = new System.Drawing.Size(190, 100);
            this.pnlCard3.TabIndex = 2;
            // 
            // lblCard3Label
            // 
            this.lblCard3Label.AutoSize = true;
            this.lblCard3Label.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblCard3Label.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(143)))), ((int)(((byte)(168)))));
            this.lblCard3Label.Location = new System.Drawing.Point(12, 14);
            this.lblCard3Label.Name = "lblCard3Label";
            this.lblCard3Label.Size = new System.Drawing.Size(71, 13);
            this.lblCard3Label.TabIndex = 0;
            this.lblCard3Label.Text = "TOTAL STOCK";
            // 
            // lblCard3Value
            // 
            this.lblCard3Value.AutoSize = true;
            this.lblCard3Value.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblCard3Value.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(234)))), ((int)(((byte)(240)))));
            this.lblCard3Value.Location = new System.Drawing.Point(12, 38);
            this.lblCard3Value.Name = "lblCard3Value";
            this.lblCard3Value.Size = new System.Drawing.Size(63, 32);
            this.lblCard3Value.TabIndex = 1;
            this.lblCard3Value.Text = "0 kg";
            // 
            // pnlCard4
            // 
            this.pnlCard4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(29)))), ((int)(((byte)(39)))));
            this.pnlCard4.Controls.Add(this.lblCard4Label);
            this.pnlCard4.Controls.Add(this.lblCard4Value);
            this.pnlCard4.Location = new System.Drawing.Point(654, 20);
            this.pnlCard4.Name = "pnlCard4";
            this.pnlCard4.Size = new System.Drawing.Size(190, 100);
            this.pnlCard4.TabIndex = 3;
            // 
            // lblCard4Label
            // 
            this.lblCard4Label.AutoSize = true;
            this.lblCard4Label.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblCard4Label.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(143)))), ((int)(((byte)(168)))));
            this.lblCard4Label.Location = new System.Drawing.Point(12, 14);
            this.lblCard4Label.Name = "lblCard4Label";
            this.lblCard4Label.Size = new System.Drawing.Size(70, 13);
            this.lblCard4Label.TabIndex = 0;
            this.lblCard4Label.Text = "CUSTOMERS";
            // 
            // lblCard4Value
            // 
            this.lblCard4Value.AutoSize = true;
            this.lblCard4Value.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblCard4Value.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(234)))), ((int)(((byte)(240)))));
            this.lblCard4Value.Location = new System.Drawing.Point(12, 38);
            this.lblCard4Value.Name = "lblCard4Value";
            this.lblCard4Value.Size = new System.Drawing.Size(28, 32);
            this.lblCard4Value.TabIndex = 1;
            this.lblCard4Value.Text = "0";
            // 
            // pnlLowStock
            // 
            this.pnlLowStock.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.pnlLowStock.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(29)))), ((int)(((byte)(39)))));
            this.pnlLowStock.Controls.Add(this.lblLowStockTitle);
            this.pnlLowStock.Controls.Add(this.lblLowStockSub);
            this.pnlLowStock.Controls.Add(this.dgvLowStock);
            this.pnlLowStock.Location = new System.Drawing.Point(24, 140);
            this.pnlLowStock.Name = "pnlLowStock";
            this.pnlLowStock.Size = new System.Drawing.Size(390, 370);
            this.pnlLowStock.TabIndex = 4;
            // 
            // lblLowStockTitle
            // 
            this.lblLowStockTitle.AutoSize = true;
            this.lblLowStockTitle.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold);
            this.lblLowStockTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(200)))), ((int)(((byte)(66)))));
            this.lblLowStockTitle.Location = new System.Drawing.Point(12, 14);
            this.lblLowStockTitle.Name = "lblLowStockTitle";
            this.lblLowStockTitle.Size = new System.Drawing.Size(111, 13);
            this.lblLowStockTitle.TabIndex = 0;
            this.lblLowStockTitle.Text = "LOW STOCK ALERTS";
            // 
            // lblLowStockSub
            // 
            this.lblLowStockSub.AutoSize = true;
            this.lblLowStockSub.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblLowStockSub.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(143)))), ((int)(((byte)(168)))));
            this.lblLowStockSub.Location = new System.Drawing.Point(12, 34);
            this.lblLowStockSub.Name = "lblLowStockSub";
            this.lblLowStockSub.Size = new System.Drawing.Size(122, 13);
            this.lblLowStockSub.TabIndex = 1;
            this.lblLowStockSub.Text = "Items below threshold";
            // 
            // dgvLowStock
            // 
            this.dgvLowStock.AllowUserToAddRows = false;
            this.dgvLowStock.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(29)))), ((int)(((byte)(39)))));
            this.dgvLowStock.BorderStyle = System.Windows.Forms.BorderStyle.None;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(38)))), ((int)(((byte)(58)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Segoe UI", 9F);
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(143)))), ((int)(((byte)(168)))));
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(42)))), ((int)(((byte)(60)))));
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(234)))), ((int)(((byte)(240)))));
            this.dgvLowStock.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(29)))), ((int)(((byte)(39)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 9F);
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(234)))), ((int)(((byte)(240)))));
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(42)))), ((int)(((byte)(60)))));
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(234)))), ((int)(((byte)(240)))));
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvLowStock.DefaultCellStyle = dataGridViewCellStyle2;
            this.dgvLowStock.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(51)))), ((int)(((byte)(71)))));
            this.dgvLowStock.Location = new System.Drawing.Point(12, 58);
            this.dgvLowStock.Name = "dgvLowStock";
            this.dgvLowStock.ReadOnly = true;
            this.dgvLowStock.RowHeadersVisible = false;
            this.dgvLowStock.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvLowStock.Size = new System.Drawing.Size(366, 295);
            this.dgvLowStock.TabIndex = 2;
            // 
            // pnlRecentTrans
            // 
            this.pnlRecentTrans.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlRecentTrans.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(29)))), ((int)(((byte)(39)))));
            this.pnlRecentTrans.Controls.Add(this.lblRecentTransTitle);
            this.pnlRecentTrans.Controls.Add(this.lblRecentTransSub);
            this.pnlRecentTrans.Controls.Add(this.dgvRecentTrans);
            this.pnlRecentTrans.Location = new System.Drawing.Point(434, 140);
            this.pnlRecentTrans.Name = "pnlRecentTrans";
            this.pnlRecentTrans.Size = new System.Drawing.Size(410, 370);
            this.pnlRecentTrans.TabIndex = 5;
            // 
            // lblRecentTransTitle
            // 
            this.lblRecentTransTitle.AutoSize = true;
            this.lblRecentTransTitle.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold);
            this.lblRecentTransTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(200)))), ((int)(((byte)(66)))));
            this.lblRecentTransTitle.Location = new System.Drawing.Point(12, 14);
            this.lblRecentTransTitle.Name = "lblRecentTransTitle";
            this.lblRecentTransTitle.Size = new System.Drawing.Size(134, 13);
            this.lblRecentTransTitle.TabIndex = 0;
            this.lblRecentTransTitle.Text = "RECENT TRANSACTIONS";
            // 
            // lblRecentTransSub
            // 
            this.lblRecentTransSub.AutoSize = true;
            this.lblRecentTransSub.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblRecentTransSub.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(143)))), ((int)(((byte)(168)))));
            this.lblRecentTransSub.Location = new System.Drawing.Point(12, 34);
            this.lblRecentTransSub.Name = "lblRecentTransSub";
            this.lblRecentTransSub.Size = new System.Drawing.Size(100, 13);
            this.lblRecentTransSub.TabIndex = 1;
            this.lblRecentTransSub.Text = "Latest 5 schedules";
            // 
            // dgvRecentTrans
            // 
            this.dgvRecentTrans.AllowUserToAddRows = false;
            this.dgvRecentTrans.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(29)))), ((int)(((byte)(39)))));
            this.dgvRecentTrans.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvRecentTrans.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvRecentTrans.DefaultCellStyle = dataGridViewCellStyle2;
            this.dgvRecentTrans.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(51)))), ((int)(((byte)(71)))));
            this.dgvRecentTrans.Location = new System.Drawing.Point(12, 58);
            this.dgvRecentTrans.Name = "dgvRecentTrans";
            this.dgvRecentTrans.ReadOnly = true;
            this.dgvRecentTrans.RowHeadersVisible = false;
            this.dgvRecentTrans.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvRecentTrans.Size = new System.Drawing.Size(386, 295);
            this.dgvRecentTrans.TabIndex = 2;
            // 
            // pnlPOS
            // 
            this.pnlPOS.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(17)))), ((int)(((byte)(23)))));
            this.pnlPOS.Controls.Add(this.pnlPOSTop);
            this.pnlPOS.Controls.Add(this.pnlPOSGrid);
            this.pnlPOS.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlPOS.Location = new System.Drawing.Point(220, 89);
            this.pnlPOS.Name = "pnlPOS";
            this.pnlPOS.Size = new System.Drawing.Size(864, 532);
            this.pnlPOS.TabIndex = 7;
            this.pnlPOS.Visible = false;
            // 
            // pnlPOSTop
            // 
            this.pnlPOSTop.Controls.Add(this.btnNewSale);
            this.pnlPOSTop.Controls.Add(this.lblSalesToday);
            this.pnlPOSTop.Controls.Add(this.lblSalesCount);
            this.pnlPOSTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlPOSTop.Location = new System.Drawing.Point(0, 0);
            this.pnlPOSTop.Name = "pnlPOSTop";
            this.pnlPOSTop.Size = new System.Drawing.Size(864, 60);
            this.pnlPOSTop.TabIndex = 0;
            // 
            // btnNewSale
            // 
            this.btnNewSale.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(200)))), ((int)(((byte)(66)))));
            this.btnNewSale.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNewSale.FlatAppearance.BorderSize = 0;
            this.btnNewSale.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNewSale.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnNewSale.ForeColor = System.Drawing.Color.Black;
            this.btnNewSale.Location = new System.Drawing.Point(20, 12);
            this.btnNewSale.Name = "btnNewSale";
            this.btnNewSale.Size = new System.Drawing.Size(140, 36);
            this.btnNewSale.TabIndex = 0;
            this.btnNewSale.Text = "+ New Sale";
            this.btnNewSale.UseVisualStyleBackColor = false;
            this.btnNewSale.Click += new System.EventHandler(this.btnNewSale_Click);
            // 
            // lblSalesToday
            // 
            this.lblSalesToday.AutoSize = true;
            this.lblSalesToday.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblSalesToday.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(200)))), ((int)(((byte)(66)))));
            this.lblSalesToday.Location = new System.Drawing.Point(175, 15);
            this.lblSalesToday.Name = "lblSalesToday";
            this.lblSalesToday.Size = new System.Drawing.Size(108, 15);
            this.lblSalesToday.TabIndex = 1;
            this.lblSalesToday.Text = "Sales Today: ₱0.00";
            // 
            // lblSalesCount
            // 
            this.lblSalesCount.AutoSize = true;
            this.lblSalesCount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(143)))), ((int)(((byte)(168)))));
            this.lblSalesCount.Location = new System.Drawing.Point(175, 35);
            this.lblSalesCount.Name = "lblSalesCount";
            this.lblSalesCount.Size = new System.Drawing.Size(74, 15);
            this.lblSalesCount.TabIndex = 2;
            this.lblSalesCount.Text = "Total Sales: 0";
            // 
            // pnlPOSGrid
            // 
            this.pnlPOSGrid.Controls.Add(this.dgvSalesHistory);
            this.pnlPOSGrid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlPOSGrid.Location = new System.Drawing.Point(0, 0);
            this.pnlPOSGrid.Name = "pnlPOSGrid";
            this.pnlPOSGrid.Padding = new System.Windows.Forms.Padding(20, 10, 20, 20);
            this.pnlPOSGrid.Size = new System.Drawing.Size(864, 532);
            this.pnlPOSGrid.TabIndex = 1;
            // 
            // dgvSalesHistory
            // 
            this.dgvSalesHistory.AllowUserToAddRows = false;
            this.dgvSalesHistory.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(29)))), ((int)(((byte)(39)))));
            this.dgvSalesHistory.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvSalesHistory.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvSalesHistory.DefaultCellStyle = dataGridViewCellStyle2;
            this.dgvSalesHistory.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvSalesHistory.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(51)))), ((int)(((byte)(71)))));
            this.dgvSalesHistory.Location = new System.Drawing.Point(20, 10);
            this.dgvSalesHistory.Name = "dgvSalesHistory";
            this.dgvSalesHistory.ReadOnly = true;
            this.dgvSalesHistory.RowHeadersVisible = false;
            this.dgvSalesHistory.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvSalesHistory.Size = new System.Drawing.Size(824, 502);
            this.dgvSalesHistory.TabIndex = 0;
            // 
            // pnlAddSale
            // 
            this.pnlAddSale.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(38)))), ((int)(((byte)(58)))));
            this.pnlAddSale.Controls.Add(this.lblAddSaleTitle);
            this.pnlAddSale.Controls.Add(this.lblSaleBuyer);
            this.pnlAddSale.Controls.Add(this.txtSaleBuyer);
            this.pnlAddSale.Controls.Add(this.lblSaleProduct);
            this.pnlAddSale.Controls.Add(this.cmbSaleProduct);
            this.pnlAddSale.Controls.Add(this.lblSaleQty);
            this.pnlAddSale.Controls.Add(this.txtSaleQty);
            this.pnlAddSale.Controls.Add(this.lblSalePriceLabel);
            this.pnlAddSale.Controls.Add(this.txtSalePrice);
            this.pnlAddSale.Controls.Add(this.lblAvailableStock);
            this.pnlAddSale.Controls.Add(this.lblSaleTotal);
            this.pnlAddSale.Controls.Add(this.btnSaveSale);
            this.pnlAddSale.Controls.Add(this.btnCancelSale);
            this.pnlAddSale.Location = new System.Drawing.Point(322, 89);
            this.pnlAddSale.Name = "pnlAddSale";
            this.pnlAddSale.Size = new System.Drawing.Size(440, 400);
            this.pnlAddSale.TabIndex = 10;
            this.pnlAddSale.Visible = false;
            // 
            // lblAddSaleTitle
            // 
            this.lblAddSaleTitle.AutoSize = true;
            this.lblAddSaleTitle.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblAddSaleTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(200)))), ((int)(((byte)(66)))));
            this.lblAddSaleTitle.Location = new System.Drawing.Point(20, 20);
            this.lblAddSaleTitle.Name = "lblAddSaleTitle";
            this.lblAddSaleTitle.Size = new System.Drawing.Size(99, 20);
            this.lblAddSaleTitle.TabIndex = 0;
            this.lblAddSaleTitle.Text = "🛒 New Sale";
            // 
            // lblSaleBuyer
            // 
            this.lblSaleBuyer.AutoSize = true;
            this.lblSaleBuyer.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.lblSaleBuyer.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(143)))), ((int)(((byte)(168)))));
            this.lblSaleBuyer.Location = new System.Drawing.Point(20, 60);
            this.lblSaleBuyer.Name = "lblSaleBuyer";
            this.lblSaleBuyer.Size = new System.Drawing.Size(79, 13);
            this.lblSaleBuyer.TabIndex = 1;
            this.lblSaleBuyer.Text = "BUYER NAME";
            // 
            // txtSaleBuyer
            // 
            this.txtSaleBuyer.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(29)))), ((int)(((byte)(39)))));
            this.txtSaleBuyer.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtSaleBuyer.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtSaleBuyer.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(234)))), ((int)(((byte)(240)))));
            this.txtSaleBuyer.Location = new System.Drawing.Point(20, 78);
            this.txtSaleBuyer.Name = "txtSaleBuyer";
            this.txtSaleBuyer.Size = new System.Drawing.Size(400, 18);
            this.txtSaleBuyer.TabIndex = 2;
            // 
            // lblSaleProduct
            // 
            this.lblSaleProduct.AutoSize = true;
            this.lblSaleProduct.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.lblSaleProduct.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(143)))), ((int)(((byte)(168)))));
            this.lblSaleProduct.Location = new System.Drawing.Point(20, 112);
            this.lblSaleProduct.Name = "lblSaleProduct";
            this.lblSaleProduct.Size = new System.Drawing.Size(58, 13);
            this.lblSaleProduct.TabIndex = 3;
            this.lblSaleProduct.Text = "PRODUCT";
            // 
            // cmbSaleProduct
            // 
            this.cmbSaleProduct.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(29)))), ((int)(((byte)(39)))));
            this.cmbSaleProduct.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSaleProduct.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(234)))), ((int)(((byte)(240)))));
            this.cmbSaleProduct.Location = new System.Drawing.Point(20, 130);
            this.cmbSaleProduct.Name = "cmbSaleProduct";
            this.cmbSaleProduct.Size = new System.Drawing.Size(400, 23);
            this.cmbSaleProduct.TabIndex = 4;
            this.cmbSaleProduct.SelectedIndexChanged += new System.EventHandler(this.cmbSaleProduct_SelectedIndexChanged);
            // 
            // lblSaleQty
            // 
            this.lblSaleQty.AutoSize = true;
            this.lblSaleQty.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.lblSaleQty.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(143)))), ((int)(((byte)(168)))));
            this.lblSaleQty.Location = new System.Drawing.Point(20, 180);
            this.lblSaleQty.Name = "lblSaleQty";
            this.lblSaleQty.Size = new System.Drawing.Size(88, 13);
            this.lblSaleQty.TabIndex = 6;
            this.lblSaleQty.Text = "QUANTITY (KG)";
            // 
            // txtSaleQty
            // 
            this.txtSaleQty.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(29)))), ((int)(((byte)(39)))));
            this.txtSaleQty.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtSaleQty.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtSaleQty.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(234)))), ((int)(((byte)(240)))));
            this.txtSaleQty.Location = new System.Drawing.Point(20, 198);
            this.txtSaleQty.Name = "txtSaleQty";
            this.txtSaleQty.Size = new System.Drawing.Size(190, 18);
            this.txtSaleQty.TabIndex = 7;
            this.txtSaleQty.TextChanged += new System.EventHandler(this.txtSaleQty_TextChanged);
            // 
            // lblSalePriceLabel
            // 
            this.lblSalePriceLabel.AutoSize = true;
            this.lblSalePriceLabel.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.lblSalePriceLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(143)))), ((int)(((byte)(168)))));
            this.lblSalePriceLabel.Location = new System.Drawing.Point(230, 180);
            this.lblSalePriceLabel.Name = "lblSalePriceLabel";
            this.lblSalePriceLabel.Size = new System.Drawing.Size(75, 13);
            this.lblSalePriceLabel.TabIndex = 8;
            this.lblSalePriceLabel.Text = "PRICE/KG (₱)";
            // 
            // txtSalePrice
            // 
            this.txtSalePrice.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(29)))), ((int)(((byte)(39)))));
            this.txtSalePrice.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtSalePrice.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtSalePrice.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(143)))), ((int)(((byte)(168)))));
            this.txtSalePrice.Location = new System.Drawing.Point(230, 198);
            this.txtSalePrice.Name = "txtSalePrice";
            this.txtSalePrice.ReadOnly = true;
            this.txtSalePrice.Size = new System.Drawing.Size(190, 18);
            this.txtSalePrice.TabIndex = 9;
            // 
            // lblAvailableStock
            // 
            this.lblAvailableStock.AutoSize = true;
            this.lblAvailableStock.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblAvailableStock.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(200)))), ((int)(((byte)(66)))));
            this.lblAvailableStock.Location = new System.Drawing.Point(20, 158);
            this.lblAvailableStock.Name = "lblAvailableStock";
            this.lblAvailableStock.Size = new System.Drawing.Size(63, 13);
            this.lblAvailableStock.TabIndex = 5;
            this.lblAvailableStock.Text = "Available: -";
            // 
            // lblSaleTotal
            // 
            this.lblSaleTotal.AutoSize = true;
            this.lblSaleTotal.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblSaleTotal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(200)))), ((int)(((byte)(66)))));
            this.lblSaleTotal.Location = new System.Drawing.Point(20, 240);
            this.lblSaleTotal.Name = "lblSaleTotal";
            this.lblSaleTotal.Size = new System.Drawing.Size(93, 20);
            this.lblSaleTotal.TabIndex = 10;
            this.lblSaleTotal.Text = "Total: ₱0.00";
            // 
            // btnSaveSale
            // 
            this.btnSaveSale.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(200)))), ((int)(((byte)(66)))));
            this.btnSaveSale.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSaveSale.FlatAppearance.BorderSize = 0;
            this.btnSaveSale.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSaveSale.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnSaveSale.ForeColor = System.Drawing.Color.Black;
            this.btnSaveSale.Location = new System.Drawing.Point(20, 320);
            this.btnSaveSale.Name = "btnSaveSale";
            this.btnSaveSale.Size = new System.Drawing.Size(180, 36);
            this.btnSaveSale.TabIndex = 11;
            this.btnSaveSale.Text = "Confirm Sale";
            this.btnSaveSale.UseVisualStyleBackColor = false;
            this.btnSaveSale.Click += new System.EventHandler(this.btnSaveSale_Click);
            // 
            // btnCancelSale
            // 
            this.btnCancelSale.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(29)))), ((int)(((byte)(39)))));
            this.btnCancelSale.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCancelSale.FlatAppearance.BorderSize = 0;
            this.btnCancelSale.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancelSale.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(234)))), ((int)(((byte)(240)))));
            this.btnCancelSale.Location = new System.Drawing.Point(220, 320);
            this.btnCancelSale.Name = "btnCancelSale";
            this.btnCancelSale.Size = new System.Drawing.Size(180, 36);
            this.btnCancelSale.TabIndex = 12;
            this.btnCancelSale.Text = "Cancel";
            this.btnCancelSale.UseVisualStyleBackColor = false;
            this.btnCancelSale.Click += new System.EventHandler(this.btnCancelSale_Click);
            // 
            // pnlCustomers
            // 
            this.pnlCustomers.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(17)))), ((int)(((byte)(23)))));
            this.pnlCustomers.Controls.Add(this.pnlCustomersTop);
            this.pnlCustomers.Controls.Add(this.pnlCustomersGrid);
            this.pnlCustomers.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlCustomers.Location = new System.Drawing.Point(220, 89);
            this.pnlCustomers.Name = "pnlCustomers";
            this.pnlCustomers.Size = new System.Drawing.Size(864, 532);
            this.pnlCustomers.TabIndex = 4;
            this.pnlCustomers.Visible = false;
            // 
            // pnlCustomersTop
            // 
            this.pnlCustomersTop.Controls.Add(this.lblCustomerCount);
            this.pnlCustomersTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlCustomersTop.Location = new System.Drawing.Point(0, 0);
            this.pnlCustomersTop.Name = "pnlCustomersTop";
            this.pnlCustomersTop.Size = new System.Drawing.Size(864, 60);
            this.pnlCustomersTop.TabIndex = 0;
            // 
            // lblCustomerCount
            // 
            this.lblCustomerCount.AutoSize = true;
            this.lblCustomerCount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(143)))), ((int)(((byte)(168)))));
            this.lblCustomerCount.Location = new System.Drawing.Point(20, 22);
            this.lblCustomerCount.Name = "lblCustomerCount";
            this.lblCustomerCount.Size = new System.Drawing.Size(105, 15);
            this.lblCustomerCount.TabIndex = 0;
            this.lblCustomerCount.Text = "Total Customers: 0";
            // 
            // pnlCustomersGrid
            // 
            this.pnlCustomersGrid.Controls.Add(this.dgvCustomers);
            this.pnlCustomersGrid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlCustomersGrid.Location = new System.Drawing.Point(0, 0);
            this.pnlCustomersGrid.Name = "pnlCustomersGrid";
            this.pnlCustomersGrid.Padding = new System.Windows.Forms.Padding(20, 10, 20, 20);
            this.pnlCustomersGrid.Size = new System.Drawing.Size(864, 532);
            this.pnlCustomersGrid.TabIndex = 1;
            // 
            // dgvCustomers
            // 
            this.dgvCustomers.AllowUserToAddRows = false;
            this.dgvCustomers.AllowUserToDeleteRows = false;
            this.dgvCustomers.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(29)))), ((int)(((byte)(39)))));
            this.dgvCustomers.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvCustomers.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvCustomers.DefaultCellStyle = dataGridViewCellStyle2;
            this.dgvCustomers.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvCustomers.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(51)))), ((int)(((byte)(71)))));
            this.dgvCustomers.Location = new System.Drawing.Point(20, 10);
            this.dgvCustomers.Name = "dgvCustomers";
            this.dgvCustomers.ReadOnly = true;
            this.dgvCustomers.RowHeadersVisible = false;
            this.dgvCustomers.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvCustomers.Size = new System.Drawing.Size(824, 502);
            this.dgvCustomers.TabIndex = 0;
            // 
            // pnlReports
            // 
            this.pnlReports.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(17)))), ((int)(((byte)(23)))));
            this.pnlReports.Controls.Add(this.pnlReportsTop);
            this.pnlReports.Controls.Add(this.pnlReportsGrid);
            this.pnlReports.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlReports.Location = new System.Drawing.Point(220, 89);
            this.pnlReports.Name = "pnlReports";
            this.pnlReports.Size = new System.Drawing.Size(864, 532);
            this.pnlReports.TabIndex = 5;
            this.pnlReports.Visible = false;
            // 
            // pnlReportsTop
            // 
            this.pnlReportsTop.Controls.Add(this.lblReportsTitle);
            this.pnlReportsTop.Controls.Add(this.btnPrintReport);
            this.pnlReportsTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlReportsTop.Location = new System.Drawing.Point(0, 0);
            this.pnlReportsTop.Name = "pnlReportsTop";
            this.pnlReportsTop.Size = new System.Drawing.Size(864, 60);
            this.pnlReportsTop.TabIndex = 0;
            // 
            // lblReportsTitle
            // 
            this.lblReportsTitle.AutoSize = true;
            this.lblReportsTitle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblReportsTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(234)))), ((int)(((byte)(240)))));
            this.lblReportsTitle.Location = new System.Drawing.Point(20, 18);
            this.lblReportsTitle.Name = "lblReportsTitle";
            this.lblReportsTitle.Size = new System.Drawing.Size(240, 19);
            this.lblReportsTitle.TabIndex = 0;
            this.lblReportsTitle.Text = "Sales & Customer Summary Reports";
            // 
            // btnPrintReport
            // 
            this.btnPrintReport.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(200)))), ((int)(((byte)(66)))));
            this.btnPrintReport.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnPrintReport.FlatAppearance.BorderSize = 0;
            this.btnPrintReport.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPrintReport.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnPrintReport.ForeColor = System.Drawing.Color.Black;
            this.btnPrintReport.Location = new System.Drawing.Point(700, 12);
            this.btnPrintReport.Name = "btnPrintReport";
            this.btnPrintReport.Size = new System.Drawing.Size(140, 36);
            this.btnPrintReport.TabIndex = 1;
            this.btnPrintReport.Text = "🖨 Print Report";
            this.btnPrintReport.UseVisualStyleBackColor = false;
            this.btnPrintReport.Click += new System.EventHandler(this.btnPrintReport_Click);
            // 
            // pnlReportsGrid
            // 
            this.pnlReportsGrid.AutoScroll = true;
            this.pnlReportsGrid.Controls.Add(this.dgvReports);
            this.pnlReportsGrid.Controls.Add(this.pnlSalesBarChart);
            this.pnlReportsGrid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlReportsGrid.Location = new System.Drawing.Point(0, 0);
            this.pnlReportsGrid.Name = "pnlReportsGrid";
            this.pnlReportsGrid.Padding = new System.Windows.Forms.Padding(20, 10, 20, 20);
            this.pnlReportsGrid.Size = new System.Drawing.Size(864, 532);
            this.pnlReportsGrid.TabIndex = 1;
            // 
            // dgvReports
            // 
            this.dgvReports.AllowUserToAddRows = false;
            this.dgvReports.AllowUserToDeleteRows = false;
            this.dgvReports.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(29)))), ((int)(((byte)(39)))));
            this.dgvReports.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvReports.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvReports.DefaultCellStyle = dataGridViewCellStyle2;
            this.dgvReports.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(51)))), ((int)(((byte)(71)))));
            this.dgvReports.Location = new System.Drawing.Point(20, 10);
            this.dgvReports.Name = "dgvReports";
            this.dgvReports.ReadOnly = true;
            this.dgvReports.RowHeadersVisible = false;
            this.dgvReports.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvReports.Size = new System.Drawing.Size(810, 220);
            this.dgvReports.TabIndex = 0;
            // 
            // pnlSalesBarChart
            // 
            this.pnlSalesBarChart.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(29)))), ((int)(((byte)(39)))));
            this.pnlSalesBarChart.Controls.Add(this.lblSalesBarChartTitle);
            this.pnlSalesBarChart.Controls.Add(this.pnlSalesBarChartScroll);
            this.pnlSalesBarChart.Location = new System.Drawing.Point(20, 245);
            this.pnlSalesBarChart.Name = "pnlSalesBarChart";
            this.pnlSalesBarChart.Size = new System.Drawing.Size(810, 270);
            this.pnlSalesBarChart.TabIndex = 1;
            // 
            // lblSalesBarChartTitle
            // 
            this.lblSalesBarChartTitle.AutoSize = true;
            this.lblSalesBarChartTitle.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold);
            this.lblSalesBarChartTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(200)))), ((int)(((byte)(66)))));
            this.lblSalesBarChartTitle.Location = new System.Drawing.Point(12, 10);
            this.lblSalesBarChartTitle.Name = "lblSalesBarChartTitle";
            this.lblSalesBarChartTitle.Size = new System.Drawing.Size(116, 13);
            this.lblSalesBarChartTitle.TabIndex = 0;
            this.lblSalesBarChartTitle.Text = "SALES PER PRODUCT";
            // 
            // pnlSalesBarChartScroll
            // 
            this.pnlSalesBarChartScroll.AutoScroll = true;
            this.pnlSalesBarChartScroll.Controls.Add(this.chartSalesPerProduct);
            this.pnlSalesBarChartScroll.Location = new System.Drawing.Point(5, 30);
            this.pnlSalesBarChartScroll.Name = "pnlSalesBarChartScroll";
            this.pnlSalesBarChartScroll.Size = new System.Drawing.Size(800, 232);
            this.pnlSalesBarChartScroll.TabIndex = 1;
            // 
            // chartSalesPerProduct
            // 
            this.chartSalesPerProduct.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(29)))), ((int)(((byte)(39)))));
            chartArea1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(29)))), ((int)(((byte)(39)))));
            chartArea1.Name = "ChartArea1";
            this.chartSalesPerProduct.ChartAreas.Add(chartArea1);
            legend1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(29)))), ((int)(((byte)(39)))));
            legend1.Enabled = false;
            legend1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(234)))), ((int)(((byte)(240)))));
            legend1.Name = "Legend1";
            this.chartSalesPerProduct.Legends.Add(legend1);
            this.chartSalesPerProduct.Location = new System.Drawing.Point(0, 0);
            this.chartSalesPerProduct.Name = "chartSalesPerProduct";
            this.chartSalesPerProduct.Size = new System.Drawing.Size(795, 228);
            this.chartSalesPerProduct.TabIndex = 0;
            // 
            // pnlCheckInventory
            // 
            this.pnlCheckInventory.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(17)))), ((int)(((byte)(23)))));
            this.pnlCheckInventory.Controls.Add(this.pnlCheckInvTop);
            this.pnlCheckInventory.Controls.Add(this.pnlCheckInvGrid);
            this.pnlCheckInventory.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlCheckInventory.Location = new System.Drawing.Point(220, 89);
            this.pnlCheckInventory.Name = "pnlCheckInventory";
            this.pnlCheckInventory.Size = new System.Drawing.Size(864, 532);
            this.pnlCheckInventory.TabIndex = 6;
            this.pnlCheckInventory.Visible = false;
            // 
            // pnlCheckInvTop
            // 
            this.pnlCheckInvTop.Controls.Add(this.lblInventoryCount);
            this.pnlCheckInvTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlCheckInvTop.Location = new System.Drawing.Point(0, 0);
            this.pnlCheckInvTop.Name = "pnlCheckInvTop";
            this.pnlCheckInvTop.Size = new System.Drawing.Size(864, 60);
            this.pnlCheckInvTop.TabIndex = 0;
            // 
            // lblInventoryCount
            // 
            this.lblInventoryCount.AutoSize = true;
            this.lblInventoryCount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(143)))), ((int)(((byte)(168)))));
            this.lblInventoryCount.Location = new System.Drawing.Point(20, 22);
            this.lblInventoryCount.Name = "lblInventoryCount";
            this.lblInventoryCount.Size = new System.Drawing.Size(163, 15);
            this.lblInventoryCount.TabIndex = 0;
            this.lblInventoryCount.Text = "Total Products: 0  (Read Only)";
            // 
            // pnlCheckInvGrid
            // 
            this.pnlCheckInvGrid.Controls.Add(this.dgvCheckInventory);
            this.pnlCheckInvGrid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlCheckInvGrid.Location = new System.Drawing.Point(0, 0);
            this.pnlCheckInvGrid.Name = "pnlCheckInvGrid";
            this.pnlCheckInvGrid.Padding = new System.Windows.Forms.Padding(20, 10, 20, 20);
            this.pnlCheckInvGrid.Size = new System.Drawing.Size(864, 532);
            this.pnlCheckInvGrid.TabIndex = 1;
            // 
            // dgvCheckInventory
            // 
            this.dgvCheckInventory.AllowUserToAddRows = false;
            this.dgvCheckInventory.AllowUserToDeleteRows = false;
            this.dgvCheckInventory.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(29)))), ((int)(((byte)(39)))));
            this.dgvCheckInventory.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvCheckInventory.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvCheckInventory.DefaultCellStyle = dataGridViewCellStyle2;
            this.dgvCheckInventory.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvCheckInventory.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(51)))), ((int)(((byte)(71)))));
            this.dgvCheckInventory.Location = new System.Drawing.Point(20, 10);
            this.dgvCheckInventory.Name = "dgvCheckInventory";
            this.dgvCheckInventory.ReadOnly = true;
            this.dgvCheckInventory.RowHeadersVisible = false;
            this.dgvCheckInventory.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvCheckInventory.Size = new System.Drawing.Size(824, 502);
            this.dgvCheckInventory.TabIndex = 0;
            // 
            // pnlTransactionLogs
            // 
            this.pnlTransactionLogs.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(17)))), ((int)(((byte)(23)))));
            this.pnlTransactionLogs.Controls.Add(this.lblTransactionLogsTitle);
            this.pnlTransactionLogs.Controls.Add(this.lblTransactionCount);
            this.pnlTransactionLogs.Controls.Add(this.dgvTransactionLogs);
            this.pnlTransactionLogs.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlTransactionLogs.Location = new System.Drawing.Point(220, 89);
            this.pnlTransactionLogs.Name = "pnlTransactionLogs";
            this.pnlTransactionLogs.Size = new System.Drawing.Size(864, 532);
            this.pnlTransactionLogs.TabIndex = 11;
            this.pnlTransactionLogs.Visible = false;
            // 
            // lblTransactionLogsTitle
            // 
            this.lblTransactionLogsTitle.AutoSize = true;
            this.lblTransactionLogsTitle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblTransactionLogsTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(234)))), ((int)(((byte)(240)))));
            this.lblTransactionLogsTitle.Location = new System.Drawing.Point(20, 18);
            this.lblTransactionLogsTitle.Name = "lblTransactionLogsTitle";
            this.lblTransactionLogsTitle.Size = new System.Drawing.Size(120, 19);
            this.lblTransactionLogsTitle.TabIndex = 0;
            this.lblTransactionLogsTitle.Text = "Transaction Logs";
            // 
            // lblTransactionCount
            // 
            this.lblTransactionCount.AutoSize = true;
            this.lblTransactionCount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(143)))), ((int)(((byte)(168)))));
            this.lblTransactionCount.Location = new System.Drawing.Point(20, 45);
            this.lblTransactionCount.Name = "lblTransactionCount";
            this.lblTransactionCount.Size = new System.Drawing.Size(114, 15);
            this.lblTransactionCount.TabIndex = 1;
            this.lblTransactionCount.Text = "Total Transactions: 0";
            // 
            // dgvTransactionLogs
            // 
            this.dgvTransactionLogs.AllowUserToAddRows = false;
            this.dgvTransactionLogs.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvTransactionLogs.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(29)))), ((int)(((byte)(39)))));
            this.dgvTransactionLogs.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvTransactionLogs.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvTransactionLogs.DefaultCellStyle = dataGridViewCellStyle2;
            this.dgvTransactionLogs.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(51)))), ((int)(((byte)(71)))));
            this.dgvTransactionLogs.Location = new System.Drawing.Point(20, 70);
            this.dgvTransactionLogs.Name = "dgvTransactionLogs";
            this.dgvTransactionLogs.ReadOnly = true;
            this.dgvTransactionLogs.RowHeadersVisible = false;
            this.dgvTransactionLogs.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvTransactionLogs.Size = new System.Drawing.Size(824, 445);
            this.dgvTransactionLogs.TabIndex = 2;
            // 
            // clockTimer
            // 
            this.clockTimer.Interval = 1000;
            this.clockTimer.Tick += new System.EventHandler(this.clockTimer_Tick);
            // 
            // SecretaryForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(17)))), ((int)(((byte)(23)))));
            this.ClientSize = new System.Drawing.Size(1084, 621);
            this.Controls.Add(this.pnlDashboard);
            this.Controls.Add(this.pnlPOS);
            this.Controls.Add(this.pnlCustomers);
            this.Controls.Add(this.pnlReports);
            this.Controls.Add(this.pnlCheckInventory);
            this.Controls.Add(this.pnlTransactionLogs);
            this.Controls.Add(this.pnlTopBar);
            this.Controls.Add(this.pnlSidebar);
            this.Controls.Add(this.pnlTitleBar);
            this.Controls.Add(this.pnlAddSale);
            this.Controls.Add(this.pnlLogoutConfirm);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.Name = "SecretaryForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "RiceFlow: Integrated POS and Stock Management System";
            this.Load += new System.EventHandler(this.SecretaryForm_Load);
            this.Resize += new System.EventHandler(this.SecretaryForm_Resize);
            this.pnlTitleBar.ResumeLayout(false);
            this.pnlTitleBar.PerformLayout();
            this.pnlSidebar.ResumeLayout(false);
            this.pnlLogo.ResumeLayout(false);
            this.pnlLogo.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picsideLogo)).EndInit();
            this.pnlUserInfo.ResumeLayout(false);
            this.pnlUserInfo.PerformLayout();
            this.pnlTopBar.ResumeLayout(false);
            this.pnlTopBar.PerformLayout();
            this.pnlClock.ResumeLayout(false);
            this.pnlClock.PerformLayout();
            this.pnlLogoutConfirm.ResumeLayout(false);
            this.pnlLogoutConfirm.PerformLayout();
            this.pnlDashboard.ResumeLayout(false);
            this.pnlCard1.ResumeLayout(false);
            this.pnlCard1.PerformLayout();
            this.pnlCard2.ResumeLayout(false);
            this.pnlCard2.PerformLayout();
            this.pnlCard3.ResumeLayout(false);
            this.pnlCard3.PerformLayout();
            this.pnlCard4.ResumeLayout(false);
            this.pnlCard4.PerformLayout();
            this.pnlLowStock.ResumeLayout(false);
            this.pnlLowStock.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLowStock)).EndInit();
            this.pnlRecentTrans.ResumeLayout(false);
            this.pnlRecentTrans.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRecentTrans)).EndInit();
            this.pnlPOS.ResumeLayout(false);
            this.pnlPOSTop.ResumeLayout(false);
            this.pnlPOSTop.PerformLayout();
            this.pnlPOSGrid.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvSalesHistory)).EndInit();
            this.pnlAddSale.ResumeLayout(false);
            this.pnlAddSale.PerformLayout();
            this.pnlCustomers.ResumeLayout(false);
            this.pnlCustomersTop.ResumeLayout(false);
            this.pnlCustomersTop.PerformLayout();
            this.pnlCustomersGrid.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvCustomers)).EndInit();
            this.pnlReports.ResumeLayout(false);
            this.pnlReportsTop.ResumeLayout(false);
            this.pnlReportsTop.PerformLayout();
            this.pnlReportsGrid.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvReports)).EndInit();
            this.pnlSalesBarChart.ResumeLayout(false);
            this.pnlSalesBarChart.PerformLayout();
            this.pnlSalesBarChartScroll.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.chartSalesPerProduct)).EndInit();
            this.pnlCheckInventory.ResumeLayout(false);
            this.pnlCheckInvTop.ResumeLayout(false);
            this.pnlCheckInvTop.PerformLayout();
            this.pnlCheckInvGrid.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvCheckInventory)).EndInit();
            this.pnlTransactionLogs.ResumeLayout(false);
            this.pnlTransactionLogs.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTransactionLogs)).EndInit();
            this.ResumeLayout(false);

        }
        #endregion

        private System.Windows.Forms.Panel pnlTitleBar;
        private System.Windows.Forms.Label lblTitleBar;
        private System.Windows.Forms.Button btnMinimize;
        private System.Windows.Forms.Button btnMaximize;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Panel pnlSidebar;
        private System.Windows.Forms.Panel pnlLogo;
        private System.Windows.Forms.PictureBox picsideLogo;
        private System.Windows.Forms.Label lblBrandName;
        private System.Windows.Forms.Label lblBrandTag;
        private System.Windows.Forms.Button btnDashboard;
        private System.Windows.Forms.Button btnPOS;
        private System.Windows.Forms.Button btnCustomers;
        private System.Windows.Forms.Button btnReports;
        private System.Windows.Forms.Button btnCheckInventory;
        private System.Windows.Forms.Button btnTransactionLogs;
        private System.Windows.Forms.Panel pnlUserInfo;
        private System.Windows.Forms.Label lblUsername;
        private System.Windows.Forms.Label lblRole;
        private System.Windows.Forms.Button btnLogout;
        private System.Windows.Forms.Panel pnlTopBar;
        private System.Windows.Forms.Label lblPageTitle;
        private System.Windows.Forms.Label lblPageSubtitle;
        private System.Windows.Forms.Panel pnlClock;
        private System.Windows.Forms.Label lblDateTime;
        private System.Windows.Forms.Panel pnlLogoutConfirm;
        private System.Windows.Forms.Label lblLogoutMsg;
        private System.Windows.Forms.Button btnLogoutYes;
        private System.Windows.Forms.Button btnLogoutNo;
        private System.Windows.Forms.Panel pnlDashboard;
        private System.Windows.Forms.Panel pnlCard1;
        private System.Windows.Forms.Label lblCard1Label;
        private System.Windows.Forms.Label lblCard1Value;
        private System.Windows.Forms.Panel pnlCard2;
        private System.Windows.Forms.Label lblCard2Label;
        private System.Windows.Forms.Label lblCard2Value;
        private System.Windows.Forms.Panel pnlCard3;
        private System.Windows.Forms.Label lblCard3Label;
        private System.Windows.Forms.Label lblCard3Value;
        private System.Windows.Forms.Panel pnlCard4;
        private System.Windows.Forms.Label lblCard4Label;
        private System.Windows.Forms.Label lblCard4Value;
        private System.Windows.Forms.Panel pnlLowStock;
        private System.Windows.Forms.Label lblLowStockTitle;
        private System.Windows.Forms.Label lblLowStockSub;
        private System.Windows.Forms.DataGridView dgvLowStock;
        private System.Windows.Forms.Panel pnlRecentTrans;
        private System.Windows.Forms.Label lblRecentTransTitle;
        private System.Windows.Forms.Label lblRecentTransSub;
        private System.Windows.Forms.DataGridView dgvRecentTrans;
        private System.Windows.Forms.Panel pnlPOS;
        private System.Windows.Forms.Panel pnlPOSTop;
        private System.Windows.Forms.Button btnNewSale;
        private System.Windows.Forms.Label lblSalesToday;
        private System.Windows.Forms.Label lblSalesCount;
        private System.Windows.Forms.Panel pnlPOSGrid;
        private System.Windows.Forms.DataGridView dgvSalesHistory;
        private System.Windows.Forms.Panel pnlAddSale;
        private System.Windows.Forms.Label lblAddSaleTitle;
        private System.Windows.Forms.Label lblSaleBuyer;
        private System.Windows.Forms.TextBox txtSaleBuyer;
        private System.Windows.Forms.Label lblSaleProduct;
        private System.Windows.Forms.ComboBox cmbSaleProduct;
        private System.Windows.Forms.Label lblSaleQty;
        private System.Windows.Forms.TextBox txtSaleQty;
        private System.Windows.Forms.Label lblSalePriceLabel;
        private System.Windows.Forms.TextBox txtSalePrice;
        private System.Windows.Forms.Label lblAvailableStock;
        private System.Windows.Forms.Label lblSaleTotal;
        private System.Windows.Forms.Button btnSaveSale;
        private System.Windows.Forms.Button btnCancelSale;
        private System.Windows.Forms.Panel pnlCustomers;
        private System.Windows.Forms.Panel pnlCustomersTop;
        private System.Windows.Forms.Label lblCustomerCount;
        private System.Windows.Forms.Panel pnlCustomersGrid;
        private System.Windows.Forms.DataGridView dgvCustomers;
        private System.Windows.Forms.Panel pnlReports;
        private System.Windows.Forms.Panel pnlReportsTop;
        private System.Windows.Forms.Label lblReportsTitle;
        private System.Windows.Forms.Button btnPrintReport;
        private System.Windows.Forms.Panel pnlReportsGrid;
        private System.Windows.Forms.DataGridView dgvReports;
        private System.Windows.Forms.Panel pnlSalesBarChart;
        private System.Windows.Forms.Label lblSalesBarChartTitle;
        private System.Windows.Forms.Panel pnlSalesBarChartScroll;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartSalesPerProduct;
        private System.Windows.Forms.Panel pnlCheckInventory;
        private System.Windows.Forms.Panel pnlCheckInvTop;
        private System.Windows.Forms.Label lblInventoryCount;
        private System.Windows.Forms.Panel pnlCheckInvGrid;
        private System.Windows.Forms.DataGridView dgvCheckInventory;
        private System.Windows.Forms.Panel pnlTransactionLogs;
        private System.Windows.Forms.Label lblTransactionLogsTitle;
        private System.Windows.Forms.Label lblTransactionCount;
        private System.Windows.Forms.DataGridView dgvTransactionLogs;
        private System.Windows.Forms.Timer clockTimer;
    }
}