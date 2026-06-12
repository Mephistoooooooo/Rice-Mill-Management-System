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
            System.Windows.Forms.DataGridViewCellStyle headerStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle cellStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();

            // ── shared DGV styles ──────────────────────────────────────────
            headerStyle.BackColor = System.Drawing.Color.FromArgb(34, 38, 58);
            headerStyle.Font = new System.Drawing.Font("Segoe UI", 9F);
            headerStyle.ForeColor = System.Drawing.Color.FromArgb(138, 143, 168);
            headerStyle.SelectionBackColor = System.Drawing.Color.FromArgb(38, 42, 60);
            headerStyle.SelectionForeColor = System.Drawing.Color.FromArgb(232, 234, 240);

            cellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            cellStyle.BackColor = System.Drawing.Color.FromArgb(26, 29, 39);
            cellStyle.Font = new System.Drawing.Font("Segoe UI", 9F);
            cellStyle.ForeColor = System.Drawing.Color.FromArgb(232, 234, 240);
            cellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(38, 42, 60);
            cellStyle.SelectionForeColor = System.Drawing.Color.FromArgb(232, 234, 240);
            cellStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.False;

            // ── declare all controls ───────────────────────────────────────
            this.clockTimer = new System.Windows.Forms.Timer(this.components);

            // Title bar
            this.pnlTitleBar = new System.Windows.Forms.Panel();
            this.lblTitleBar = new System.Windows.Forms.Label();
            this.btnMinimize = new System.Windows.Forms.Button();
            this.btnMaximize = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();

            // Sidebar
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

            // Top bar
            this.pnlTopBar = new System.Windows.Forms.Panel();
            this.lblPageTitle = new System.Windows.Forms.Label();
            this.lblPageSubtitle = new System.Windows.Forms.Label();
            this.pnlClock = new System.Windows.Forms.Panel();
            this.lblDateTime = new System.Windows.Forms.Label();

            // Logout confirm
            this.pnlLogoutConfirm = new System.Windows.Forms.Panel();
            this.lblLogoutMsg = new System.Windows.Forms.Label();
            this.btnLogoutYes = new System.Windows.Forms.Button();
            this.btnLogoutNo = new System.Windows.Forms.Button();

            // Dashboard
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

            // POS
            this.pnlPOS = new System.Windows.Forms.Panel();
            this.pnlPOSTop = new System.Windows.Forms.Panel();
            this.btnNewSale = new System.Windows.Forms.Button();
            this.lblSalesToday = new System.Windows.Forms.Label();
            this.lblSalesCount = new System.Windows.Forms.Label();
            this.txtPOSSearch = new System.Windows.Forms.TextBox();
            this.pnlPOSGrid = new System.Windows.Forms.Panel();
            this.dgvSalesHistory = new System.Windows.Forms.DataGridView();

            // POS Add Sale panel (full cart UI)
            this.pnlAddSale = new System.Windows.Forms.Panel();
            this.lblAddSaleTitle = new System.Windows.Forms.Label();
            // buyer
            this.lblSaleBuyer = new System.Windows.Forms.Label();
            this.txtSaleBuyer = new System.Windows.Forms.TextBox();
            // divider label
            this.lblAddItemHeader = new System.Windows.Forms.Label();
            // product + qty + price row
            this.lblSaleProduct = new System.Windows.Forms.Label();
            this.cmbSaleProduct = new System.Windows.Forms.ComboBox();
            this.lblSaleQty = new System.Windows.Forms.Label();
            this.txtSaleQty = new System.Windows.Forms.TextBox();
            this.lblSalePriceLabel = new System.Windows.Forms.Label();
            this.txtSalePrice = new System.Windows.Forms.TextBox();
            this.lblAvailableStock = new System.Windows.Forms.Label();
            this.lblSaleTotal = new System.Windows.Forms.Label();
            this.btnAddToCart = new System.Windows.Forms.Button();
            // cart
            this.lblCartHeader = new System.Windows.Forms.Label();
            this.dgvCart = new System.Windows.Forms.DataGridView();
            this.lblCartTotal = new System.Windows.Forms.Label();
            // bottom buttons
            this.btnConfirmSale = new System.Windows.Forms.Button();
            this.btnCancelSale = new System.Windows.Forms.Button();

            // Customers
            this.pnlCustomers = new System.Windows.Forms.Panel();
            this.pnlCustomersTop = new System.Windows.Forms.Panel();
            this.lblCustomerCount = new System.Windows.Forms.Label();
            this.txtCustomerSearch = new System.Windows.Forms.TextBox();
            this.pnlCustomersGrid = new System.Windows.Forms.Panel();
            this.dgvCustomers = new System.Windows.Forms.DataGridView();

            // Reports
            this.pnlReports = new System.Windows.Forms.Panel();
            this.pnlReportsTop = new System.Windows.Forms.Panel();
            this.lblReportsTitle = new System.Windows.Forms.Label();
            this.cmbReportPeriod = new System.Windows.Forms.ComboBox();
            this.btnPrintReport = new System.Windows.Forms.Button();
            this.pnlReportsGrid = new System.Windows.Forms.Panel();
            this.dgvReports = new System.Windows.Forms.DataGridView();
            this.pnlSalesBarChart = new System.Windows.Forms.Panel();
            this.lblSalesBarChartTitle = new System.Windows.Forms.Label();
            this.pnlSalesBarChartScroll = new System.Windows.Forms.Panel();
            this.chartSalesPerProduct = new System.Windows.Forms.DataVisualization.Charting.Chart();

            // Check Inventory
            this.pnlCheckInventory = new System.Windows.Forms.Panel();
            this.pnlCheckInvTop = new System.Windows.Forms.Panel();
            this.lblInventoryCount = new System.Windows.Forms.Label();
            this.txtInventorySearch = new System.Windows.Forms.TextBox();
            this.pnlCheckInvGrid = new System.Windows.Forms.Panel();
            this.dgvCheckInventory = new System.Windows.Forms.DataGridView();

            // Transaction Logs
            this.pnlTransactionLogs = new System.Windows.Forms.Panel();
            this.lblTransactionLogsTitle = new System.Windows.Forms.Label();
            this.lblTransactionCount = new System.Windows.Forms.Label();
            this.txtTransactionSearch = new System.Windows.Forms.TextBox();
            this.dgvTransactionLogs = new System.Windows.Forms.DataGridView();

            // ── suspend layouts ───────────────────────────────────────────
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
            ((System.ComponentModel.ISupportInitialize)(this.dgvCart)).BeginInit();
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

            // ═══════════════════════════════════════════════════════════════
            // TITLE BAR
            // ═══════════════════════════════════════════════════════════════
            this.pnlTitleBar.BackColor = System.Drawing.Color.FromArgb(26, 29, 39);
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

            this.lblTitleBar.AutoSize = true;
            this.lblTitleBar.ForeColor = System.Drawing.Color.FromArgb(138, 143, 168);
            this.lblTitleBar.Location = new System.Drawing.Point(10, 10);
            this.lblTitleBar.Name = "lblTitleBar";
            this.lblTitleBar.Text = "RiceFlow: Integrated POS and Stock Management System";

            this.btnMinimize.Anchor = (System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right);
            this.btnMinimize.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnMinimize.FlatAppearance.BorderSize = 0;
            this.btnMinimize.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMinimize.ForeColor = System.Drawing.Color.FromArgb(138, 143, 168);
            this.btnMinimize.Location = new System.Drawing.Point(984, 0);
            this.btnMinimize.Name = "btnMinimize";
            this.btnMinimize.Size = new System.Drawing.Size(32, 35);
            this.btnMinimize.Text = "─";
            this.btnMinimize.Click += new System.EventHandler(this.btnMinimize_Click);

            this.btnMaximize.Anchor = (System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right);
            this.btnMaximize.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnMaximize.FlatAppearance.BorderSize = 0;
            this.btnMaximize.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMaximize.ForeColor = System.Drawing.Color.FromArgb(138, 143, 168);
            this.btnMaximize.Location = new System.Drawing.Point(1016, 0);
            this.btnMaximize.Name = "btnMaximize";
            this.btnMaximize.Size = new System.Drawing.Size(32, 35);
            this.btnMaximize.Text = "🗖";
            this.btnMaximize.Click += new System.EventHandler(this.btnMaximize_Click);

            this.btnClose.Anchor = (System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right);
            this.btnClose.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnClose.FlatAppearance.BorderSize = 0;
            this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClose.ForeColor = System.Drawing.Color.FromArgb(138, 143, 168);
            this.btnClose.Location = new System.Drawing.Point(1048, 0);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(32, 35);
            this.btnClose.Text = "✕";
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);

            // ═══════════════════════════════════════════════════════════════
            // SIDEBAR
            // ═══════════════════════════════════════════════════════════════
            this.pnlSidebar.BackColor = System.Drawing.Color.FromArgb(26, 29, 39);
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

            // Logo panel
            this.pnlLogo.Controls.Add(this.picsideLogo);
            this.pnlLogo.Controls.Add(this.lblBrandName);
            this.pnlLogo.Controls.Add(this.lblBrandTag);
            this.pnlLogo.Location = new System.Drawing.Point(0, 0);
            this.pnlLogo.Name = "pnlLogo";
            this.pnlLogo.Size = new System.Drawing.Size(220, 68);

            this.picsideLogo.BackColor = System.Drawing.Color.FromArgb(26, 29, 39);
            this.picsideLogo.Image = ((System.Drawing.Image)(resources.GetObject("picsideLogo.Image")));
            this.picsideLogo.Location = new System.Drawing.Point(12, 16);
            this.picsideLogo.Name = "picsideLogo";
            this.picsideLogo.Size = new System.Drawing.Size(36, 36);
            this.picsideLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;

            this.lblBrandName.AutoSize = true;
            this.lblBrandName.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold);
            this.lblBrandName.ForeColor = System.Drawing.Color.FromArgb(245, 200, 66);
            this.lblBrandName.Location = new System.Drawing.Point(56, 18);
            this.lblBrandName.Text = "RiceFlow";

            this.lblBrandTag.AutoSize = true;
            this.lblBrandTag.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblBrandTag.ForeColor = System.Drawing.Color.FromArgb(138, 143, 168);
            this.lblBrandTag.Location = new System.Drawing.Point(56, 40);
            this.lblBrandTag.Text = "RFMS v1.0";

            // btnDashboard
            this.btnDashboard.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDashboard.FlatAppearance.BorderSize = 0;
            this.btnDashboard.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDashboard.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnDashboard.ForeColor = System.Drawing.Color.FromArgb(138, 143, 168);
            this.btnDashboard.Location = new System.Drawing.Point(0, 82);
            this.btnDashboard.Padding = new System.Windows.Forms.Padding(15, 0, 0, 0);
            this.btnDashboard.Size = new System.Drawing.Size(220, 42);
            this.btnDashboard.Text = "📊  Dashboard";
            this.btnDashboard.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnDashboard.Click += new System.EventHandler(this.btnDashboard_Click);

            // btnPOS
            this.btnPOS.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnPOS.FlatAppearance.BorderSize = 0;
            this.btnPOS.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPOS.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnPOS.ForeColor = System.Drawing.Color.FromArgb(138, 143, 168);
            this.btnPOS.Location = new System.Drawing.Point(0, 124);
            this.btnPOS.Padding = new System.Windows.Forms.Padding(15, 0, 0, 0);
            this.btnPOS.Size = new System.Drawing.Size(220, 42);
            this.btnPOS.Text = "🛒  POS / Sales";
            this.btnPOS.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnPOS.Click += new System.EventHandler(this.btnPOS_Click);

            // btnCustomers
            this.btnCustomers.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCustomers.FlatAppearance.BorderSize = 0;
            this.btnCustomers.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCustomers.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnCustomers.ForeColor = System.Drawing.Color.FromArgb(138, 143, 168);
            this.btnCustomers.Location = new System.Drawing.Point(0, 166);
            this.btnCustomers.Padding = new System.Windows.Forms.Padding(15, 0, 0, 0);
            this.btnCustomers.Size = new System.Drawing.Size(220, 42);
            this.btnCustomers.Text = "👥  Customers";
            this.btnCustomers.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnCustomers.Click += new System.EventHandler(this.btnCustomers_Click);

            // btnReports
            this.btnReports.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnReports.FlatAppearance.BorderSize = 0;
            this.btnReports.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReports.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnReports.ForeColor = System.Drawing.Color.FromArgb(138, 143, 168);
            this.btnReports.Location = new System.Drawing.Point(0, 208);
            this.btnReports.Padding = new System.Windows.Forms.Padding(15, 0, 0, 0);
            this.btnReports.Size = new System.Drawing.Size(220, 42);
            this.btnReports.Text = "📄  Reports";
            this.btnReports.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnReports.Click += new System.EventHandler(this.btnReports_Click);

            // btnCheckInventory
            this.btnCheckInventory.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCheckInventory.FlatAppearance.BorderSize = 0;
            this.btnCheckInventory.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCheckInventory.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnCheckInventory.ForeColor = System.Drawing.Color.FromArgb(138, 143, 168);
            this.btnCheckInventory.Location = new System.Drawing.Point(0, 250);
            this.btnCheckInventory.Padding = new System.Windows.Forms.Padding(15, 0, 0, 0);
            this.btnCheckInventory.Size = new System.Drawing.Size(220, 42);
            this.btnCheckInventory.Text = "🔍  Check Inventory";
            this.btnCheckInventory.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnCheckInventory.Click += new System.EventHandler(this.btnCheckInventory_Click);

            // btnTransactionLogs
            this.btnTransactionLogs.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTransactionLogs.FlatAppearance.BorderSize = 0;
            this.btnTransactionLogs.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTransactionLogs.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnTransactionLogs.ForeColor = System.Drawing.Color.FromArgb(138, 143, 168);
            this.btnTransactionLogs.Location = new System.Drawing.Point(0, 292);
            this.btnTransactionLogs.Padding = new System.Windows.Forms.Padding(15, 0, 0, 0);
            this.btnTransactionLogs.Size = new System.Drawing.Size(220, 42);
            this.btnTransactionLogs.Text = "📋  Transaction Logs";
            this.btnTransactionLogs.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnTransactionLogs.Click += new System.EventHandler(this.btnTransactionLogs_Click);

            // User info panel
            this.pnlUserInfo.Controls.Add(this.lblUsername);
            this.pnlUserInfo.Controls.Add(this.lblRole);
            this.pnlUserInfo.Controls.Add(this.btnLogout);
            this.pnlUserInfo.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlUserInfo.Location = new System.Drawing.Point(0, 506);
            this.pnlUserInfo.Size = new System.Drawing.Size(220, 80);

            this.lblUsername.AutoSize = true;
            this.lblUsername.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblUsername.ForeColor = System.Drawing.Color.FromArgb(232, 234, 240);
            this.lblUsername.Location = new System.Drawing.Point(12, 8);
            this.lblUsername.Text = "secretary";

            this.lblRole.AutoSize = true;
            this.lblRole.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblRole.ForeColor = System.Drawing.Color.FromArgb(138, 143, 168);
            this.lblRole.Location = new System.Drawing.Point(12, 24);
            this.lblRole.Text = "Secretary";

            this.btnLogout.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLogout.FlatAppearance.BorderSize = 0;
            this.btnLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogout.ForeColor = System.Drawing.Color.FromArgb(240, 82, 82);
            this.btnLogout.Location = new System.Drawing.Point(10, 48);
            this.btnLogout.Size = new System.Drawing.Size(180, 25);
            this.btnLogout.Text = "⏻  Logout";
            this.btnLogout.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);

            // ═══════════════════════════════════════════════════════════════
            // TOP BAR
            // ═══════════════════════════════════════════════════════════════
            this.pnlTopBar.BackColor = System.Drawing.Color.FromArgb(26, 29, 39);
            this.pnlTopBar.Controls.Add(this.lblPageTitle);
            this.pnlTopBar.Controls.Add(this.lblPageSubtitle);
            this.pnlTopBar.Controls.Add(this.pnlClock);
            this.pnlTopBar.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTopBar.Location = new System.Drawing.Point(220, 35);
            this.pnlTopBar.Name = "pnlTopBar";
            this.pnlTopBar.Size = new System.Drawing.Size(864, 54);

            this.lblPageTitle.AutoSize = true;
            this.lblPageTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblPageTitle.ForeColor = System.Drawing.Color.FromArgb(232, 234, 240);
            this.lblPageTitle.Location = new System.Drawing.Point(20, 8);
            this.lblPageTitle.Text = "Dashboard";

            this.lblPageSubtitle.AutoSize = true;
            this.lblPageSubtitle.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblPageSubtitle.ForeColor = System.Drawing.Color.FromArgb(138, 143, 168);
            this.lblPageSubtitle.Location = new System.Drawing.Point(21, 32);
            this.lblPageSubtitle.Text = "Overview of today\'s operations";

            this.pnlClock.Anchor = (System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right);
            this.pnlClock.BackColor = System.Drawing.Color.FromArgb(34, 38, 58);
            this.pnlClock.Controls.Add(this.lblDateTime);
            this.pnlClock.Location = new System.Drawing.Point(614, 9);
            this.pnlClock.Size = new System.Drawing.Size(230, 36);

            this.lblDateTime.AutoSize = true;
            this.lblDateTime.ForeColor = System.Drawing.Color.FromArgb(138, 143, 168);
            this.lblDateTime.Location = new System.Drawing.Point(10, 10);
            this.lblDateTime.Text = "--";

            // ═══════════════════════════════════════════════════════════════
            // LOGOUT CONFIRM
            // ═══════════════════════════════════════════════════════════════
            this.pnlLogoutConfirm.BackColor = System.Drawing.Color.FromArgb(34, 38, 58);
            this.pnlLogoutConfirm.Controls.Add(this.lblLogoutMsg);
            this.pnlLogoutConfirm.Controls.Add(this.btnLogoutYes);
            this.pnlLogoutConfirm.Controls.Add(this.btnLogoutNo);
            this.pnlLogoutConfirm.Location = new System.Drawing.Point(392, 235);
            this.pnlLogoutConfirm.Name = "pnlLogoutConfirm";
            this.pnlLogoutConfirm.Size = new System.Drawing.Size(300, 150);
            this.pnlLogoutConfirm.Visible = false;

            this.lblLogoutMsg.AutoSize = true;
            this.lblLogoutMsg.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Italic);
            this.lblLogoutMsg.ForeColor = System.Drawing.Color.FromArgb(232, 234, 240);
            this.lblLogoutMsg.Location = new System.Drawing.Point(20, 35);
            this.lblLogoutMsg.Text = "Are you sure you want to logout?";

            this.btnLogoutYes.BackColor = System.Drawing.Color.FromArgb(240, 82, 82);
            this.btnLogoutYes.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLogoutYes.FlatAppearance.BorderSize = 0;
            this.btnLogoutYes.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogoutYes.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnLogoutYes.ForeColor = System.Drawing.Color.Black;
            this.btnLogoutYes.Location = new System.Drawing.Point(20, 95);
            this.btnLogoutYes.Size = new System.Drawing.Size(120, 32);
            this.btnLogoutYes.Text = "Yes, Logout";
            this.btnLogoutYes.Click += new System.EventHandler(this.btnLogoutYes_Click);

            this.btnLogoutNo.BackColor = System.Drawing.Color.FromArgb(26, 29, 39);
            this.btnLogoutNo.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLogoutNo.FlatAppearance.BorderSize = 0;
            this.btnLogoutNo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogoutNo.ForeColor = System.Drawing.Color.FromArgb(232, 234, 240);
            this.btnLogoutNo.Location = new System.Drawing.Point(160, 95);
            this.btnLogoutNo.Size = new System.Drawing.Size(100, 32);
            this.btnLogoutNo.Text = "Cancel";
            this.btnLogoutNo.Click += new System.EventHandler(this.btnLogoutNo_Click);

            // ═══════════════════════════════════════════════════════════════
            // DASHBOARD
            // ═══════════════════════════════════════════════════════════════
            this.pnlDashboard.BackColor = System.Drawing.Color.FromArgb(15, 17, 23);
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

            // pnlCard1
            this.pnlCard1.BackColor = System.Drawing.Color.FromArgb(26, 29, 39);
            this.pnlCard1.Controls.Add(this.lblCard1Label);
            this.pnlCard1.Controls.Add(this.lblCard1Value);
            this.pnlCard1.Location = new System.Drawing.Point(24, 20);
            this.pnlCard1.Size = new System.Drawing.Size(190, 100);
            this.lblCard1Label.AutoSize = true;
            this.lblCard1Label.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblCard1Label.ForeColor = System.Drawing.Color.FromArgb(138, 143, 168);
            this.lblCard1Label.Location = new System.Drawing.Point(12, 14);
            this.lblCard1Label.Text = "SALES TODAY";
            this.lblCard1Value.AutoSize = true;
            this.lblCard1Value.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblCard1Value.ForeColor = System.Drawing.Color.FromArgb(232, 234, 240);
            this.lblCard1Value.Location = new System.Drawing.Point(12, 38);
            this.lblCard1Value.Text = "₱0";

            // pnlCard2
            this.pnlCard2.BackColor = System.Drawing.Color.FromArgb(26, 29, 39);
            this.pnlCard2.Controls.Add(this.lblCard2Label);
            this.pnlCard2.Controls.Add(this.lblCard2Value);
            this.pnlCard2.Location = new System.Drawing.Point(234, 20);
            this.pnlCard2.Size = new System.Drawing.Size(190, 100);
            this.lblCard2Label.AutoSize = true;
            this.lblCard2Label.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblCard2Label.ForeColor = System.Drawing.Color.FromArgb(138, 143, 168);
            this.lblCard2Label.Location = new System.Drawing.Point(12, 14);
            this.lblCard2Label.Text = "ORDERS TODAY";
            this.lblCard2Value.AutoSize = true;
            this.lblCard2Value.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblCard2Value.ForeColor = System.Drawing.Color.FromArgb(232, 234, 240);
            this.lblCard2Value.Location = new System.Drawing.Point(12, 38);
            this.lblCard2Value.Text = "0";

            // pnlCard3
            this.pnlCard3.BackColor = System.Drawing.Color.FromArgb(26, 29, 39);
            this.pnlCard3.Controls.Add(this.lblCard3Label);
            this.pnlCard3.Controls.Add(this.lblCard3Value);
            this.pnlCard3.Location = new System.Drawing.Point(444, 20);
            this.pnlCard3.Size = new System.Drawing.Size(190, 100);
            this.lblCard3Label.AutoSize = true;
            this.lblCard3Label.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblCard3Label.ForeColor = System.Drawing.Color.FromArgb(138, 143, 168);
            this.lblCard3Label.Location = new System.Drawing.Point(12, 14);
            this.lblCard3Label.Text = "TOTAL STOCK";
            this.lblCard3Value.AutoSize = true;
            this.lblCard3Value.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblCard3Value.ForeColor = System.Drawing.Color.FromArgb(232, 234, 240);
            this.lblCard3Value.Location = new System.Drawing.Point(12, 38);
            this.lblCard3Value.Text = "0 kg";

            // pnlCard4
            this.pnlCard4.BackColor = System.Drawing.Color.FromArgb(26, 29, 39);
            this.pnlCard4.Controls.Add(this.lblCard4Label);
            this.pnlCard4.Controls.Add(this.lblCard4Value);
            this.pnlCard4.Location = new System.Drawing.Point(654, 20);
            this.pnlCard4.Size = new System.Drawing.Size(190, 100);
            this.lblCard4Label.AutoSize = true;
            this.lblCard4Label.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblCard4Label.ForeColor = System.Drawing.Color.FromArgb(138, 143, 168);
            this.lblCard4Label.Location = new System.Drawing.Point(12, 14);
            this.lblCard4Label.Text = "CUSTOMERS";
            this.lblCard4Value.AutoSize = true;
            this.lblCard4Value.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblCard4Value.ForeColor = System.Drawing.Color.FromArgb(232, 234, 240);
            this.lblCard4Value.Location = new System.Drawing.Point(12, 38);
            this.lblCard4Value.Text = "0";

            // Low stock panel
            this.pnlLowStock.Anchor = (System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left);
            this.pnlLowStock.BackColor = System.Drawing.Color.FromArgb(26, 29, 39);
            this.pnlLowStock.Controls.Add(this.lblLowStockTitle);
            this.pnlLowStock.Controls.Add(this.lblLowStockSub);
            this.pnlLowStock.Controls.Add(this.dgvLowStock);
            this.pnlLowStock.Location = new System.Drawing.Point(24, 140);
            this.pnlLowStock.Name = "pnlLowStock";
            this.pnlLowStock.Size = new System.Drawing.Size(390, 370);

            this.lblLowStockTitle.AutoSize = true;
            this.lblLowStockTitle.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold);
            this.lblLowStockTitle.ForeColor = System.Drawing.Color.FromArgb(245, 200, 66);
            this.lblLowStockTitle.Location = new System.Drawing.Point(12, 14);
            this.lblLowStockTitle.Text = "LOW STOCK ALERTS";

            this.lblLowStockSub.AutoSize = true;
            this.lblLowStockSub.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblLowStockSub.ForeColor = System.Drawing.Color.FromArgb(138, 143, 168);
            this.lblLowStockSub.Location = new System.Drawing.Point(12, 34);
            this.lblLowStockSub.Text = "Items below threshold";

            this.dgvLowStock.AllowUserToAddRows = false;
            this.dgvLowStock.BackgroundColor = System.Drawing.Color.FromArgb(26, 29, 39);
            this.dgvLowStock.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvLowStock.ColumnHeadersDefaultCellStyle = headerStyle;
            this.dgvLowStock.DefaultCellStyle = cellStyle;
            this.dgvLowStock.GridColor = System.Drawing.Color.FromArgb(46, 51, 71);
            this.dgvLowStock.Location = new System.Drawing.Point(12, 58);
            this.dgvLowStock.ReadOnly = true;
            this.dgvLowStock.RowHeadersVisible = false;
            this.dgvLowStock.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvLowStock.Size = new System.Drawing.Size(366, 295);

            // Recent transactions panel
            this.pnlRecentTrans.Anchor = (System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right);
            this.pnlRecentTrans.BackColor = System.Drawing.Color.FromArgb(26, 29, 39);
            this.pnlRecentTrans.Controls.Add(this.lblRecentTransTitle);
            this.pnlRecentTrans.Controls.Add(this.lblRecentTransSub);
            this.pnlRecentTrans.Controls.Add(this.dgvRecentTrans);
            this.pnlRecentTrans.Location = new System.Drawing.Point(434, 140);
            this.pnlRecentTrans.Name = "pnlRecentTrans";
            this.pnlRecentTrans.Size = new System.Drawing.Size(410, 370);

            this.lblRecentTransTitle.AutoSize = true;
            this.lblRecentTransTitle.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold);
            this.lblRecentTransTitle.ForeColor = System.Drawing.Color.FromArgb(245, 200, 66);
            this.lblRecentTransTitle.Location = new System.Drawing.Point(12, 14);
            this.lblRecentTransTitle.Text = "RECENT TRANSACTIONS";

            this.lblRecentTransSub.AutoSize = true;
            this.lblRecentTransSub.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblRecentTransSub.ForeColor = System.Drawing.Color.FromArgb(138, 143, 168);
            this.lblRecentTransSub.Location = new System.Drawing.Point(12, 34);
            this.lblRecentTransSub.Text = "Latest 5 schedules";

            this.dgvRecentTrans.AllowUserToAddRows = false;
            this.dgvRecentTrans.BackgroundColor = System.Drawing.Color.FromArgb(26, 29, 39);
            this.dgvRecentTrans.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvRecentTrans.ColumnHeadersDefaultCellStyle = headerStyle;
            this.dgvRecentTrans.DefaultCellStyle = cellStyle;
            this.dgvRecentTrans.GridColor = System.Drawing.Color.FromArgb(46, 51, 71);
            this.dgvRecentTrans.Location = new System.Drawing.Point(12, 58);
            this.dgvRecentTrans.ReadOnly = true;
            this.dgvRecentTrans.RowHeadersVisible = false;
            this.dgvRecentTrans.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvRecentTrans.Size = new System.Drawing.Size(386, 295);

            // ═══════════════════════════════════════════════════════════════
            // POS PAGE
            // ═══════════════════════════════════════════════════════════════
            this.pnlPOS.BackColor = System.Drawing.Color.FromArgb(15, 17, 23);
            this.pnlPOS.Controls.Add(this.pnlPOSTop);
            this.pnlPOS.Controls.Add(this.pnlPOSGrid);
            this.pnlPOS.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlPOS.Location = new System.Drawing.Point(220, 89);
            this.pnlPOS.Name = "pnlPOS";
            this.pnlPOS.Size = new System.Drawing.Size(864, 532);
            this.pnlPOS.Visible = false;

            // POS top bar
            this.pnlPOSTop.Controls.Add(this.btnNewSale);
            this.pnlPOSTop.Controls.Add(this.lblSalesToday);
            this.pnlPOSTop.Controls.Add(this.lblSalesCount);
            this.pnlPOSTop.Controls.Add(this.txtPOSSearch);
            this.pnlPOSTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlPOSTop.Location = new System.Drawing.Point(0, 0);
            this.pnlPOSTop.Name = "pnlPOSTop";
            this.pnlPOSTop.Size = new System.Drawing.Size(864, 60);

            this.btnNewSale.BackColor = System.Drawing.Color.FromArgb(245, 200, 66);
            this.btnNewSale.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNewSale.FlatAppearance.BorderSize = 0;
            this.btnNewSale.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNewSale.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnNewSale.ForeColor = System.Drawing.Color.Black;
            this.btnNewSale.Location = new System.Drawing.Point(20, 12);
            this.btnNewSale.Name = "btnNewSale";
            this.btnNewSale.Size = new System.Drawing.Size(130, 36);
            this.btnNewSale.Text = "+ New Sale";
            this.btnNewSale.Click += new System.EventHandler(this.btnNewSale_Click);

            this.lblSalesToday.AutoSize = true;
            this.lblSalesToday.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblSalesToday.ForeColor = System.Drawing.Color.FromArgb(245, 200, 66);
            this.lblSalesToday.Location = new System.Drawing.Point(165, 15);
            this.lblSalesToday.Text = "Sales Today: ₱0.00";

            this.lblSalesCount.AutoSize = true;
            this.lblSalesCount.ForeColor = System.Drawing.Color.FromArgb(138, 143, 168);
            this.lblSalesCount.Location = new System.Drawing.Point(165, 35);
            this.lblSalesCount.Text = "Total Sales: 0";

            // Search box — POS
            this.txtPOSSearch.BackColor = System.Drawing.Color.FromArgb(34, 38, 58);
            this.txtPOSSearch.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtPOSSearch.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtPOSSearch.ForeColor = System.Drawing.Color.FromArgb(232, 234, 240);
            this.txtPOSSearch.Location = new System.Drawing.Point(610, 18);
            this.txtPOSSearch.Name = "txtPOSSearch";
            this.txtPOSSearch.Size = new System.Drawing.Size(230, 23);
            this.txtPOSSearch.TextChanged += new System.EventHandler(this.txtPOSSearch_TextChanged);

            // POS grid
            this.pnlPOSGrid.Controls.Add(this.dgvSalesHistory);
            this.pnlPOSGrid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlPOSGrid.Location = new System.Drawing.Point(0, 0);
            this.pnlPOSGrid.Name = "pnlPOSGrid";
            this.pnlPOSGrid.Padding = new System.Windows.Forms.Padding(20, 10, 20, 20);
            this.pnlPOSGrid.Size = new System.Drawing.Size(864, 532);

            this.dgvSalesHistory.AllowUserToAddRows = false;
            this.dgvSalesHistory.BackgroundColor = System.Drawing.Color.FromArgb(26, 29, 39);
            this.dgvSalesHistory.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvSalesHistory.ColumnHeadersDefaultCellStyle = headerStyle;
            this.dgvSalesHistory.DefaultCellStyle = cellStyle;
            this.dgvSalesHistory.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvSalesHistory.GridColor = System.Drawing.Color.FromArgb(46, 51, 71);
            this.dgvSalesHistory.Location = new System.Drawing.Point(20, 10);
            this.dgvSalesHistory.Name = "dgvSalesHistory";
            this.dgvSalesHistory.ReadOnly = true;
            this.dgvSalesHistory.RowHeadersVisible = false;
            this.dgvSalesHistory.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvSalesHistory.Size = new System.Drawing.Size(824, 502);

            // ═══════════════════════════════════════════════════════════════
            // ADD SALE PANEL  (cart-based, full layout)
            // ═══════════════════════════════════════════════════════════════
            // Panel size: 560 wide × 560 tall — clean, no overlap
            this.pnlAddSale.BackColor = System.Drawing.Color.FromArgb(34, 38, 58);
            this.pnlAddSale.Controls.Add(this.lblAddSaleTitle);
            this.pnlAddSale.Controls.Add(this.lblSaleBuyer);
            this.pnlAddSale.Controls.Add(this.txtSaleBuyer);
            this.pnlAddSale.Controls.Add(this.lblAddItemHeader);
            this.pnlAddSale.Controls.Add(this.lblSaleProduct);
            this.pnlAddSale.Controls.Add(this.cmbSaleProduct);
            this.pnlAddSale.Controls.Add(this.lblAvailableStock);
            this.pnlAddSale.Controls.Add(this.lblSaleQty);
            this.pnlAddSale.Controls.Add(this.txtSaleQty);
            this.pnlAddSale.Controls.Add(this.lblSalePriceLabel);
            this.pnlAddSale.Controls.Add(this.txtSalePrice);
            this.pnlAddSale.Controls.Add(this.lblSaleTotal);
            this.pnlAddSale.Controls.Add(this.btnAddToCart);
            this.pnlAddSale.Controls.Add(this.lblCartHeader);
            this.pnlAddSale.Controls.Add(this.dgvCart);
            this.pnlAddSale.Controls.Add(this.lblCartTotal);
            this.pnlAddSale.Controls.Add(this.btnConfirmSale);
            this.pnlAddSale.Controls.Add(this.btnCancelSale);
            this.pnlAddSale.Location = new System.Drawing.Point(262, 89);
            this.pnlAddSale.Name = "pnlAddSale";
            this.pnlAddSale.Size = new System.Drawing.Size(560, 570);
            this.pnlAddSale.Visible = false;

            // Title
            this.lblAddSaleTitle.AutoSize = true;
            this.lblAddSaleTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblAddSaleTitle.ForeColor = System.Drawing.Color.FromArgb(245, 200, 66);
            this.lblAddSaleTitle.Location = new System.Drawing.Point(20, 18);
            this.lblAddSaleTitle.Text = "🛒  New Sale";

            // ── Buyer Name ────────────────────────────
            this.lblSaleBuyer.AutoSize = true;
            this.lblSaleBuyer.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.lblSaleBuyer.ForeColor = System.Drawing.Color.FromArgb(138, 143, 168);
            this.lblSaleBuyer.Location = new System.Drawing.Point(20, 56);
            this.lblSaleBuyer.Text = "BUYER NAME";

            this.txtSaleBuyer.BackColor = System.Drawing.Color.FromArgb(26, 29, 39);
            this.txtSaleBuyer.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtSaleBuyer.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtSaleBuyer.ForeColor = System.Drawing.Color.FromArgb(232, 234, 240);
            this.txtSaleBuyer.Location = new System.Drawing.Point(20, 74);
            this.txtSaleBuyer.Name = "txtSaleBuyer";
            this.txtSaleBuyer.Size = new System.Drawing.Size(516, 20);

            // ── Section divider ───────────────────────
            this.lblAddItemHeader.AutoSize = true;
            this.lblAddItemHeader.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.lblAddItemHeader.ForeColor = System.Drawing.Color.FromArgb(245, 200, 66);
            this.lblAddItemHeader.Location = new System.Drawing.Point(20, 110);
            this.lblAddItemHeader.Text = "ADD ITEM TO CART";

            // ── Product combo ─────────────────────────
            this.lblSaleProduct.AutoSize = true;
            this.lblSaleProduct.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.lblSaleProduct.ForeColor = System.Drawing.Color.FromArgb(138, 143, 168);
            this.lblSaleProduct.Location = new System.Drawing.Point(20, 132);
            this.lblSaleProduct.Text = "PRODUCT";

            this.cmbSaleProduct.BackColor = System.Drawing.Color.FromArgb(26, 29, 39);
            this.cmbSaleProduct.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSaleProduct.ForeColor = System.Drawing.Color.FromArgb(232, 234, 240);
            this.cmbSaleProduct.Location = new System.Drawing.Point(20, 150);
            this.cmbSaleProduct.Name = "cmbSaleProduct";
            this.cmbSaleProduct.Size = new System.Drawing.Size(516, 23);
            this.cmbSaleProduct.SelectedIndexChanged += new System.EventHandler(this.cmbSaleProduct_SelectedIndexChanged);

            this.lblAvailableStock.AutoSize = true;
            this.lblAvailableStock.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblAvailableStock.ForeColor = System.Drawing.Color.FromArgb(245, 200, 66);
            this.lblAvailableStock.Location = new System.Drawing.Point(20, 178);
            this.lblAvailableStock.Text = "Available: -";

            // ── Qty + Price row ───────────────────────
            this.lblSaleQty.AutoSize = true;
            this.lblSaleQty.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.lblSaleQty.ForeColor = System.Drawing.Color.FromArgb(138, 143, 168);
            this.lblSaleQty.Location = new System.Drawing.Point(20, 200);
            this.lblSaleQty.Text = "QUANTITY (KG)";

            this.txtSaleQty.BackColor = System.Drawing.Color.FromArgb(26, 29, 39);
            this.txtSaleQty.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtSaleQty.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtSaleQty.ForeColor = System.Drawing.Color.FromArgb(232, 234, 240);
            this.txtSaleQty.Location = new System.Drawing.Point(20, 218);
            this.txtSaleQty.Name = "txtSaleQty";
            this.txtSaleQty.Size = new System.Drawing.Size(230, 20);
            this.txtSaleQty.TextChanged += new System.EventHandler(this.txtSaleQty_TextChanged);

            this.lblSalePriceLabel.AutoSize = true;
            this.lblSalePriceLabel.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.lblSalePriceLabel.ForeColor = System.Drawing.Color.FromArgb(138, 143, 168);
            this.lblSalePriceLabel.Location = new System.Drawing.Point(270, 200);
            this.lblSalePriceLabel.Text = "PRICE / KG (₱)";

            this.txtSalePrice.BackColor = System.Drawing.Color.FromArgb(26, 29, 39);
            this.txtSalePrice.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtSalePrice.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtSalePrice.ForeColor = System.Drawing.Color.FromArgb(138, 143, 168);
            this.txtSalePrice.Location = new System.Drawing.Point(270, 218);
            this.txtSalePrice.Name = "txtSalePrice";
            this.txtSalePrice.ReadOnly = true;
            this.txtSalePrice.Size = new System.Drawing.Size(190, 20);

            // Item total + Add button
            this.lblSaleTotal.AutoSize = true;
            this.lblSaleTotal.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblSaleTotal.ForeColor = System.Drawing.Color.FromArgb(245, 200, 66);
            this.lblSaleTotal.Location = new System.Drawing.Point(20, 250);
            this.lblSaleTotal.Text = "Item Total: ₱0.00";

            this.btnAddToCart.BackColor = System.Drawing.Color.FromArgb(58, 70, 100);
            this.btnAddToCart.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAddToCart.FlatAppearance.BorderSize = 0;
            this.btnAddToCart.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddToCart.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnAddToCart.ForeColor = System.Drawing.Color.FromArgb(232, 234, 240);
            this.btnAddToCart.Location = new System.Drawing.Point(380, 244);
            this.btnAddToCart.Name = "btnAddToCart";
            this.btnAddToCart.Size = new System.Drawing.Size(156, 34);
            this.btnAddToCart.Text = "+ Add to Cart";
            this.btnAddToCart.Click += new System.EventHandler(this.btnAddToCart_Click);

            // ── Cart grid ─────────────────────────────
            this.lblCartHeader.AutoSize = true;
            this.lblCartHeader.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.lblCartHeader.ForeColor = System.Drawing.Color.FromArgb(245, 200, 66);
            this.lblCartHeader.Location = new System.Drawing.Point(20, 292);
            this.lblCartHeader.Text = "CART";

            this.dgvCart.AllowUserToAddRows = false;
            this.dgvCart.BackgroundColor = System.Drawing.Color.FromArgb(26, 29, 39);
            this.dgvCart.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvCart.ColumnHeadersDefaultCellStyle = headerStyle;
            this.dgvCart.DefaultCellStyle = cellStyle;
            this.dgvCart.GridColor = System.Drawing.Color.FromArgb(46, 51, 71);
            this.dgvCart.Location = new System.Drawing.Point(20, 312);
            this.dgvCart.Name = "dgvCart";
            this.dgvCart.ReadOnly = false;
            this.dgvCart.RowHeadersVisible = false;
            this.dgvCart.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvCart.Size = new System.Drawing.Size(516, 130);

            this.lblCartTotal.AutoSize = true;
            this.lblCartTotal.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblCartTotal.ForeColor = System.Drawing.Color.FromArgb(245, 200, 66);
            this.lblCartTotal.Location = new System.Drawing.Point(20, 452);
            this.lblCartTotal.Text = "Cart Total: ₱0.00";

            // ── Bottom buttons ────────────────────────
            this.btnConfirmSale.BackColor = System.Drawing.Color.FromArgb(245, 200, 66);
            this.btnConfirmSale.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnConfirmSale.FlatAppearance.BorderSize = 0;
            this.btnConfirmSale.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnConfirmSale.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnConfirmSale.ForeColor = System.Drawing.Color.Black;
            this.btnConfirmSale.Location = new System.Drawing.Point(20, 496);
            this.btnConfirmSale.Name = "btnConfirmSale";
            this.btnConfirmSale.Size = new System.Drawing.Size(240, 40);
            this.btnConfirmSale.Text = "✔  Confirm Sale";
            this.btnConfirmSale.Click += new System.EventHandler(this.btnConfirmSale_Click);

            this.btnCancelSale.BackColor = System.Drawing.Color.FromArgb(26, 29, 39);
            this.btnCancelSale.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCancelSale.FlatAppearance.BorderSize = 0;
            this.btnCancelSale.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancelSale.ForeColor = System.Drawing.Color.FromArgb(232, 234, 240);
            this.btnCancelSale.Location = new System.Drawing.Point(280, 496);
            this.btnCancelSale.Name = "btnCancelSale";
            this.btnCancelSale.Size = new System.Drawing.Size(256, 40);
            this.btnCancelSale.Text = "Cancel";
            this.btnCancelSale.Click += new System.EventHandler(this.btnCancelSale_Click);

            // ═══════════════════════════════════════════════════════════════
            // CUSTOMERS PAGE
            // ═══════════════════════════════════════════════════════════════
            this.pnlCustomers.BackColor = System.Drawing.Color.FromArgb(15, 17, 23);
            this.pnlCustomers.Controls.Add(this.pnlCustomersTop);
            this.pnlCustomers.Controls.Add(this.pnlCustomersGrid);
            this.pnlCustomers.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlCustomers.Location = new System.Drawing.Point(220, 89);
            this.pnlCustomers.Name = "pnlCustomers";
            this.pnlCustomers.Size = new System.Drawing.Size(864, 532);
            this.pnlCustomers.Visible = false;

            this.pnlCustomersTop.Controls.Add(this.lblCustomerCount);
            this.pnlCustomersTop.Controls.Add(this.txtCustomerSearch);
            this.pnlCustomersTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlCustomersTop.Location = new System.Drawing.Point(0, 0);
            this.pnlCustomersTop.Name = "pnlCustomersTop";
            this.pnlCustomersTop.Size = new System.Drawing.Size(864, 60);

            this.lblCustomerCount.AutoSize = true;
            this.lblCustomerCount.ForeColor = System.Drawing.Color.FromArgb(138, 143, 168);
            this.lblCustomerCount.Location = new System.Drawing.Point(20, 22);
            this.lblCustomerCount.Text = "Total Customers: 0";

            this.txtCustomerSearch.BackColor = System.Drawing.Color.FromArgb(34, 38, 58);
            this.txtCustomerSearch.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtCustomerSearch.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtCustomerSearch.ForeColor = System.Drawing.Color.FromArgb(232, 234, 240);
            this.txtCustomerSearch.Location = new System.Drawing.Point(610, 18);
            this.txtCustomerSearch.Name = "txtCustomerSearch";
            this.txtCustomerSearch.Size = new System.Drawing.Size(230, 23);
            this.txtCustomerSearch.TextChanged += new System.EventHandler(this.txtCustomerSearch_TextChanged);

            this.pnlCustomersGrid.Controls.Add(this.dgvCustomers);
            this.pnlCustomersGrid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlCustomersGrid.Location = new System.Drawing.Point(0, 0);
            this.pnlCustomersGrid.Name = "pnlCustomersGrid";
            this.pnlCustomersGrid.Padding = new System.Windows.Forms.Padding(20, 10, 20, 20);
            this.pnlCustomersGrid.Size = new System.Drawing.Size(864, 532);

            this.dgvCustomers.AllowUserToAddRows = false;
            this.dgvCustomers.AllowUserToDeleteRows = false;
            this.dgvCustomers.BackgroundColor = System.Drawing.Color.FromArgb(26, 29, 39);
            this.dgvCustomers.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvCustomers.ColumnHeadersDefaultCellStyle = headerStyle;
            this.dgvCustomers.DefaultCellStyle = cellStyle;
            this.dgvCustomers.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvCustomers.GridColor = System.Drawing.Color.FromArgb(46, 51, 71);
            this.dgvCustomers.Location = new System.Drawing.Point(20, 10);
            this.dgvCustomers.Name = "dgvCustomers";
            this.dgvCustomers.ReadOnly = false;
            this.dgvCustomers.RowHeadersVisible = false;
            this.dgvCustomers.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvCustomers.Size = new System.Drawing.Size(824, 502);

            // ═══════════════════════════════════════════════════════════════
            // REPORTS PAGE
            // ═══════════════════════════════════════════════════════════════
            this.pnlReports.BackColor = System.Drawing.Color.FromArgb(15, 17, 23);
            this.pnlReports.Controls.Add(this.pnlReportsTop);
            this.pnlReports.Controls.Add(this.pnlReportsGrid);
            this.pnlReports.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlReports.Location = new System.Drawing.Point(220, 89);
            this.pnlReports.Name = "pnlReports";
            this.pnlReports.Size = new System.Drawing.Size(864, 532);
            this.pnlReports.Visible = false;

            this.pnlReportsTop.Controls.Add(this.lblReportsTitle);
            this.pnlReportsTop.Controls.Add(this.cmbReportPeriod);
            this.pnlReportsTop.Controls.Add(this.btnPrintReport);
            this.pnlReportsTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlReportsTop.Location = new System.Drawing.Point(0, 0);
            this.pnlReportsTop.Name = "pnlReportsTop";
            this.pnlReportsTop.Size = new System.Drawing.Size(864, 60);

            this.lblReportsTitle.AutoSize = true;
            this.lblReportsTitle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblReportsTitle.ForeColor = System.Drawing.Color.FromArgb(232, 234, 240);
            this.lblReportsTitle.Location = new System.Drawing.Point(20, 18);
            this.lblReportsTitle.Text = "Sales & Customer Summary Reports";

            // Period filter
            this.cmbReportPeriod.BackColor = System.Drawing.Color.FromArgb(34, 38, 58);
            this.cmbReportPeriod.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbReportPeriod.ForeColor = System.Drawing.Color.FromArgb(232, 234, 240);
            this.cmbReportPeriod.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cmbReportPeriod.Items.AddRange(new object[] { "Daily", "Weekly", "Monthly", "Yearly" });
            this.cmbReportPeriod.Location = new System.Drawing.Point(440, 16);
            this.cmbReportPeriod.Name = "cmbReportPeriod";
            this.cmbReportPeriod.Size = new System.Drawing.Size(120, 28);
            this.cmbReportPeriod.SelectedIndex = 0;
            this.cmbReportPeriod.SelectedIndexChanged += new System.EventHandler(this.cmbReportPeriod_SelectedIndexChanged);

            this.btnPrintReport.BackColor = System.Drawing.Color.FromArgb(245, 200, 66);
            this.btnPrintReport.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnPrintReport.FlatAppearance.BorderSize = 0;
            this.btnPrintReport.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPrintReport.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnPrintReport.ForeColor = System.Drawing.Color.Black;
            this.btnPrintReport.Location = new System.Drawing.Point(700, 12);
            this.btnPrintReport.Name = "btnPrintReport";
            this.btnPrintReport.Size = new System.Drawing.Size(140, 36);
            this.btnPrintReport.Text = "🖨 Print Report";
            this.btnPrintReport.Click += new System.EventHandler(this.btnPrintReport_Click);

            this.pnlReportsGrid.AutoScroll = true;
            this.pnlReportsGrid.Controls.Add(this.dgvReports);
            this.pnlReportsGrid.Controls.Add(this.pnlSalesBarChart);
            this.pnlReportsGrid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlReportsGrid.Location = new System.Drawing.Point(0, 0);
            this.pnlReportsGrid.Name = "pnlReportsGrid";
            this.pnlReportsGrid.Padding = new System.Windows.Forms.Padding(20, 10, 20, 20);
            this.pnlReportsGrid.Size = new System.Drawing.Size(864, 532);

            this.dgvReports.AllowUserToAddRows = false;
            this.dgvReports.AllowUserToDeleteRows = false;
            this.dgvReports.BackgroundColor = System.Drawing.Color.FromArgb(26, 29, 39);
            this.dgvReports.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvReports.ColumnHeadersDefaultCellStyle = headerStyle;
            this.dgvReports.DefaultCellStyle = cellStyle;
            this.dgvReports.GridColor = System.Drawing.Color.FromArgb(46, 51, 71);
            this.dgvReports.Location = new System.Drawing.Point(20, 10);
            this.dgvReports.Name = "dgvReports";
            this.dgvReports.ReadOnly = true;
            this.dgvReports.RowHeadersVisible = false;
            this.dgvReports.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvReports.Size = new System.Drawing.Size(810, 220);

            this.pnlSalesBarChart.BackColor = System.Drawing.Color.FromArgb(26, 29, 39);
            this.pnlSalesBarChart.Controls.Add(this.lblSalesBarChartTitle);
            this.pnlSalesBarChart.Controls.Add(this.pnlSalesBarChartScroll);
            this.pnlSalesBarChart.Location = new System.Drawing.Point(20, 245);
            this.pnlSalesBarChart.Name = "pnlSalesBarChart";
            this.pnlSalesBarChart.Size = new System.Drawing.Size(810, 270);

            this.lblSalesBarChartTitle.AutoSize = true;
            this.lblSalesBarChartTitle.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold);
            this.lblSalesBarChartTitle.ForeColor = System.Drawing.Color.FromArgb(245, 200, 66);
            this.lblSalesBarChartTitle.Location = new System.Drawing.Point(12, 10);
            this.lblSalesBarChartTitle.Text = "SALES PER PRODUCT";

            this.pnlSalesBarChartScroll.AutoScroll = true;
            this.pnlSalesBarChartScroll.Controls.Add(this.chartSalesPerProduct);
            this.pnlSalesBarChartScroll.Location = new System.Drawing.Point(5, 30);
            this.pnlSalesBarChartScroll.Name = "pnlSalesBarChartScroll";
            this.pnlSalesBarChartScroll.Size = new System.Drawing.Size(800, 232);

            chartArea1.BackColor = System.Drawing.Color.FromArgb(26, 29, 39);
            chartArea1.Name = "ChartArea1";
            this.chartSalesPerProduct.BackColor = System.Drawing.Color.FromArgb(26, 29, 39);
            this.chartSalesPerProduct.ChartAreas.Add(chartArea1);
            legend1.BackColor = System.Drawing.Color.FromArgb(26, 29, 39);
            legend1.Enabled = false;
            legend1.Name = "Legend1";
            this.chartSalesPerProduct.Legends.Add(legend1);
            this.chartSalesPerProduct.Location = new System.Drawing.Point(0, 0);
            this.chartSalesPerProduct.Name = "chartSalesPerProduct";
            this.chartSalesPerProduct.Size = new System.Drawing.Size(795, 228);

            // ═══════════════════════════════════════════════════════════════
            // CHECK INVENTORY PAGE
            // ═══════════════════════════════════════════════════════════════
            this.pnlCheckInventory.BackColor = System.Drawing.Color.FromArgb(15, 17, 23);
            this.pnlCheckInventory.Controls.Add(this.pnlCheckInvTop);
            this.pnlCheckInventory.Controls.Add(this.pnlCheckInvGrid);
            this.pnlCheckInventory.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlCheckInventory.Location = new System.Drawing.Point(220, 89);
            this.pnlCheckInventory.Name = "pnlCheckInventory";
            this.pnlCheckInventory.Size = new System.Drawing.Size(864, 532);
            this.pnlCheckInventory.Visible = false;

            this.pnlCheckInvTop.Controls.Add(this.lblInventoryCount);
            this.pnlCheckInvTop.Controls.Add(this.txtInventorySearch);
            this.pnlCheckInvTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlCheckInvTop.Location = new System.Drawing.Point(0, 0);
            this.pnlCheckInvTop.Name = "pnlCheckInvTop";
            this.pnlCheckInvTop.Size = new System.Drawing.Size(864, 60);

            this.lblInventoryCount.AutoSize = true;
            this.lblInventoryCount.ForeColor = System.Drawing.Color.FromArgb(138, 143, 168);
            this.lblInventoryCount.Location = new System.Drawing.Point(20, 22);
            this.lblInventoryCount.Text = "Total Products: 0  (Read Only)";

            this.txtInventorySearch.BackColor = System.Drawing.Color.FromArgb(34, 38, 58);
            this.txtInventorySearch.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtInventorySearch.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtInventorySearch.ForeColor = System.Drawing.Color.FromArgb(232, 234, 240);
            this.txtInventorySearch.Location = new System.Drawing.Point(610, 18);
            this.txtInventorySearch.Name = "txtInventorySearch";
            this.txtInventorySearch.Size = new System.Drawing.Size(230, 23);
            this.txtInventorySearch.TextChanged += new System.EventHandler(this.txtInventorySearch_TextChanged);

            this.pnlCheckInvGrid.Controls.Add(this.dgvCheckInventory);
            this.pnlCheckInvGrid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlCheckInvGrid.Location = new System.Drawing.Point(0, 0);
            this.pnlCheckInvGrid.Name = "pnlCheckInvGrid";
            this.pnlCheckInvGrid.Padding = new System.Windows.Forms.Padding(20, 10, 20, 20);
            this.pnlCheckInvGrid.Size = new System.Drawing.Size(864, 532);

            this.dgvCheckInventory.AllowUserToAddRows = false;
            this.dgvCheckInventory.AllowUserToDeleteRows = false;
            this.dgvCheckInventory.BackgroundColor = System.Drawing.Color.FromArgb(26, 29, 39);
            this.dgvCheckInventory.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvCheckInventory.ColumnHeadersDefaultCellStyle = headerStyle;
            this.dgvCheckInventory.DefaultCellStyle = cellStyle;
            this.dgvCheckInventory.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvCheckInventory.GridColor = System.Drawing.Color.FromArgb(46, 51, 71);
            this.dgvCheckInventory.Location = new System.Drawing.Point(20, 10);
            this.dgvCheckInventory.Name = "dgvCheckInventory";
            this.dgvCheckInventory.ReadOnly = true;
            this.dgvCheckInventory.RowHeadersVisible = false;
            this.dgvCheckInventory.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvCheckInventory.Size = new System.Drawing.Size(824, 502);

            // ═══════════════════════════════════════════════════════════════
            // TRANSACTION LOGS PAGE
            // ═══════════════════════════════════════════════════════════════
            this.pnlTransactionLogs.BackColor = System.Drawing.Color.FromArgb(15, 17, 23);
            this.pnlTransactionLogs.Controls.Add(this.lblTransactionLogsTitle);
            this.pnlTransactionLogs.Controls.Add(this.lblTransactionCount);
            this.pnlTransactionLogs.Controls.Add(this.txtTransactionSearch);
            this.pnlTransactionLogs.Controls.Add(this.dgvTransactionLogs);
            this.pnlTransactionLogs.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlTransactionLogs.Location = new System.Drawing.Point(220, 89);
            this.pnlTransactionLogs.Name = "pnlTransactionLogs";
            this.pnlTransactionLogs.Size = new System.Drawing.Size(864, 532);
            this.pnlTransactionLogs.Visible = false;

            this.lblTransactionLogsTitle.AutoSize = true;
            this.lblTransactionLogsTitle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblTransactionLogsTitle.ForeColor = System.Drawing.Color.FromArgb(232, 234, 240);
            this.lblTransactionLogsTitle.Location = new System.Drawing.Point(20, 18);
            this.lblTransactionLogsTitle.Text = "Transaction Logs";

            this.lblTransactionCount.AutoSize = true;
            this.lblTransactionCount.ForeColor = System.Drawing.Color.FromArgb(138, 143, 168);
            this.lblTransactionCount.Location = new System.Drawing.Point(20, 45);
            this.lblTransactionCount.Text = "Total Transactions: 0";

            this.txtTransactionSearch.BackColor = System.Drawing.Color.FromArgb(34, 38, 58);
            this.txtTransactionSearch.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtTransactionSearch.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtTransactionSearch.ForeColor = System.Drawing.Color.FromArgb(232, 234, 240);
            this.txtTransactionSearch.Location = new System.Drawing.Point(610, 18);
            this.txtTransactionSearch.Name = "txtTransactionSearch";
            this.txtTransactionSearch.Size = new System.Drawing.Size(230, 23);
            this.txtTransactionSearch.TextChanged += new System.EventHandler(this.txtTransactionSearch_TextChanged);

            this.dgvTransactionLogs.AllowUserToAddRows = false;
            this.dgvTransactionLogs.Anchor = (System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right);
            this.dgvTransactionLogs.BackgroundColor = System.Drawing.Color.FromArgb(26, 29, 39);
            this.dgvTransactionLogs.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvTransactionLogs.ColumnHeadersDefaultCellStyle = headerStyle;
            this.dgvTransactionLogs.DefaultCellStyle = cellStyle;
            this.dgvTransactionLogs.GridColor = System.Drawing.Color.FromArgb(46, 51, 71);
            this.dgvTransactionLogs.Location = new System.Drawing.Point(20, 70);
            this.dgvTransactionLogs.Name = "dgvTransactionLogs";
            this.dgvTransactionLogs.ReadOnly = true;
            this.dgvTransactionLogs.RowHeadersVisible = false;
            this.dgvTransactionLogs.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvTransactionLogs.Size = new System.Drawing.Size(824, 445);

            // ═══════════════════════════════════════════════════════════════
            // CLOCK TIMER
            // ═══════════════════════════════════════════════════════════════
            this.clockTimer.Interval = 1000;
            this.clockTimer.Tick += new System.EventHandler(this.clockTimer_Tick);

            // ═══════════════════════════════════════════════════════════════
            // MAIN FORM
            // ═══════════════════════════════════════════════════════════════
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(15, 17, 23);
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

            // ── resume layouts ─────────────────────────────────────────────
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
            ((System.ComponentModel.ISupportInitialize)(this.dgvCart)).EndInit();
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

        // ── field declarations ─────────────────────────────────────────────
        private System.Windows.Forms.Timer clockTimer;
        private System.Windows.Forms.Panel pnlTitleBar;
        private System.Windows.Forms.Label lblTitleBar;
        private System.Windows.Forms.Button btnMinimize, btnMaximize, btnClose;
        private System.Windows.Forms.Panel pnlSidebar;
        private System.Windows.Forms.Panel pnlLogo;
        private System.Windows.Forms.PictureBox picsideLogo;
        private System.Windows.Forms.Label lblBrandName, lblBrandTag;
        private System.Windows.Forms.Button btnDashboard, btnPOS, btnCustomers, btnReports, btnCheckInventory, btnTransactionLogs;
        private System.Windows.Forms.Panel pnlUserInfo;
        private System.Windows.Forms.Label lblUsername, lblRole;
        private System.Windows.Forms.Button btnLogout;
        private System.Windows.Forms.Panel pnlTopBar;
        private System.Windows.Forms.Label lblPageTitle, lblPageSubtitle;
        private System.Windows.Forms.Panel pnlClock;
        private System.Windows.Forms.Label lblDateTime;
        private System.Windows.Forms.Panel pnlLogoutConfirm;
        private System.Windows.Forms.Label lblLogoutMsg;
        private System.Windows.Forms.Button btnLogoutYes, btnLogoutNo;
        private System.Windows.Forms.Panel pnlDashboard;
        private System.Windows.Forms.Panel pnlCard1, pnlCard2, pnlCard3, pnlCard4;
        private System.Windows.Forms.Label lblCard1Label, lblCard1Value;
        private System.Windows.Forms.Label lblCard2Label, lblCard2Value;
        private System.Windows.Forms.Label lblCard3Label, lblCard3Value;
        private System.Windows.Forms.Label lblCard4Label, lblCard4Value;
        private System.Windows.Forms.Panel pnlLowStock;
        private System.Windows.Forms.Label lblLowStockTitle, lblLowStockSub;
        private System.Windows.Forms.DataGridView dgvLowStock;
        private System.Windows.Forms.Panel pnlRecentTrans;
        private System.Windows.Forms.Label lblRecentTransTitle, lblRecentTransSub;
        private System.Windows.Forms.DataGridView dgvRecentTrans;
        private System.Windows.Forms.Panel pnlPOS;
        private System.Windows.Forms.Panel pnlPOSTop;
        private System.Windows.Forms.Button btnNewSale;
        private System.Windows.Forms.Label lblSalesToday, lblSalesCount;
        private System.Windows.Forms.TextBox txtPOSSearch;
        private System.Windows.Forms.Panel pnlPOSGrid;
        private System.Windows.Forms.DataGridView dgvSalesHistory;
        private System.Windows.Forms.Panel pnlAddSale;
        private System.Windows.Forms.Label lblAddSaleTitle;
        private System.Windows.Forms.Label lblSaleBuyer;
        private System.Windows.Forms.TextBox txtSaleBuyer;
        private System.Windows.Forms.Label lblAddItemHeader;
        private System.Windows.Forms.Label lblSaleProduct;
        private System.Windows.Forms.ComboBox cmbSaleProduct;
        private System.Windows.Forms.Label lblAvailableStock;
        private System.Windows.Forms.Label lblSaleQty;
        private System.Windows.Forms.TextBox txtSaleQty;
        private System.Windows.Forms.Label lblSalePriceLabel;
        private System.Windows.Forms.TextBox txtSalePrice;
        private System.Windows.Forms.Label lblSaleTotal;
        private System.Windows.Forms.Button btnAddToCart;
        private System.Windows.Forms.Label lblCartHeader;
        private System.Windows.Forms.DataGridView dgvCart;
        private System.Windows.Forms.Label lblCartTotal;
        private System.Windows.Forms.Button btnConfirmSale, btnCancelSale;
        private System.Windows.Forms.Panel pnlCustomers;
        private System.Windows.Forms.Panel pnlCustomersTop;
        private System.Windows.Forms.Label lblCustomerCount;
        private System.Windows.Forms.TextBox txtCustomerSearch;
        private System.Windows.Forms.Panel pnlCustomersGrid;
        private System.Windows.Forms.DataGridView dgvCustomers;
        private System.Windows.Forms.Panel pnlReports;
        private System.Windows.Forms.Panel pnlReportsTop;
        private System.Windows.Forms.Label lblReportsTitle;
        private System.Windows.Forms.ComboBox cmbReportPeriod;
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
        private System.Windows.Forms.TextBox txtInventorySearch;
        private System.Windows.Forms.Panel pnlCheckInvGrid;
        private System.Windows.Forms.DataGridView dgvCheckInventory;
        private System.Windows.Forms.Panel pnlTransactionLogs;
        private System.Windows.Forms.Label lblTransactionLogsTitle, lblTransactionCount;
        private System.Windows.Forms.TextBox txtTransactionSearch;
        private System.Windows.Forms.DataGridView dgvTransactionLogs;
    }
}