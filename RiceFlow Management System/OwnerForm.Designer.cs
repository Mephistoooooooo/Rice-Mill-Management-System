using System.Windows.Forms.DataVisualization.Charting;

namespace RiceFlow_Management_System
{
    partial class OwnerForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(OwnerForm));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea2 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend2 = new System.Windows.Forms.DataVisualization.Charting.Legend();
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
            this.btnReports = new System.Windows.Forms.Button();
            this.btnExpenses = new System.Windows.Forms.Button();
            this.btnActivityLog = new System.Windows.Forms.Button();
            this.btnAccountManagement = new System.Windows.Forms.Button();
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
            this.pnlRecentTrans = new System.Windows.Forms.Panel();
            this.lblRecentTransTitle = new System.Windows.Forms.Label();
            this.lblRecentTransSub = new System.Windows.Forms.Label();
            this.dgvRecentTrans = new System.Windows.Forms.DataGridView();
            this.pnlReports = new System.Windows.Forms.Panel();
            this.pnlReportsTop = new System.Windows.Forms.Panel();
            this.lblReportsTitle = new System.Windows.Forms.Label();
            this.btnPrintReport = new System.Windows.Forms.Button();
            this.pnlReportsGrid = new System.Windows.Forms.Panel();
            this.pnlChartsRow = new System.Windows.Forms.Panel();
            this.pnlBarChartContainer = new System.Windows.Forms.Panel();
            this.lblBarChartTitle = new System.Windows.Forms.Label();
            this.chartSalesPerProduct = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.pnlPieChartContainer = new System.Windows.Forms.Panel();
            this.lblPieChartTitle = new System.Windows.Forms.Label();
            this.chartExpenseBreakdown = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.pnlCustomerSummary = new System.Windows.Forms.Panel();
            this.lblCustomerTitle = new System.Windows.Forms.Label();
            this.dgvCustomerSummary = new System.Windows.Forms.DataGridView();
            this.pnlExpenses = new System.Windows.Forms.Panel();
            this.pnlExpensesTop = new System.Windows.Forms.Panel();
            this.btnAddExpenseOpen = new System.Windows.Forms.Button();
            this.lblExpenseCount = new System.Windows.Forms.Label();
            this.pnlExpensesGrid = new System.Windows.Forms.Panel();
            this.dgvExpenseList = new System.Windows.Forms.DataGridView();
            this.pnlAddExpense = new System.Windows.Forms.Panel();
            this.lblAddExpenseTitle = new System.Windows.Forms.Label();
            this.lblExpCycle = new System.Windows.Forms.Label();
            this.cmbExpenseCycle = new System.Windows.Forms.ComboBox();
            this.lblExpType = new System.Windows.Forms.Label();
            this.cmbExpenseType = new System.Windows.Forms.ComboBox();
            this.lblExpDate = new System.Windows.Forms.Label();
            this.dtpExpenseDate = new System.Windows.Forms.DateTimePicker();
            this.lblExpAmount = new System.Windows.Forms.Label();
            this.txtExpenseAmount = new System.Windows.Forms.TextBox();
            this.lblExpNotes = new System.Windows.Forms.Label();
            this.txtExpenseNotes = new System.Windows.Forms.TextBox();
            this.btnSaveExpense = new System.Windows.Forms.Button();
            this.btnCancelExpense = new System.Windows.Forms.Button();
            this.pnlActivityLog = new System.Windows.Forms.Panel();
            this.lblActivityLogTitle = new System.Windows.Forms.Label();
            this.lblActivityLogCount = new System.Windows.Forms.Label();
            this.dgvActivityLog = new System.Windows.Forms.DataGridView();
            this.pnlAccountManagement = new System.Windows.Forms.Panel();
            this.lblAccountMgmtTitle = new System.Windows.Forms.Label();
            this.lblAccountCount = new System.Windows.Forms.Label();
            this.btnAddAccount = new System.Windows.Forms.Button();
            this.dgvAccounts = new System.Windows.Forms.DataGridView();
            this.pnlAddAccount = new System.Windows.Forms.Panel();
            this.lblAddAccountTitle = new System.Windows.Forms.Label();
            this.lblAccUsername = new System.Windows.Forms.Label();
            this.txtAccUsername = new System.Windows.Forms.TextBox();
            this.lblAccFullName = new System.Windows.Forms.Label();
            this.txtAccFullName = new System.Windows.Forms.TextBox();
            this.lblAccPassword = new System.Windows.Forms.Label();
            this.txtAccPassword = new System.Windows.Forms.TextBox();
            this.lblAccRole = new System.Windows.Forms.Label();
            this.cmbAccRole = new System.Windows.Forms.ComboBox();
            this.btnSaveAccount = new System.Windows.Forms.Button();
            this.btnCancelAccount = new System.Windows.Forms.Button();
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
            this.pnlRecentTrans.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRecentTrans)).BeginInit();
            this.pnlReports.SuspendLayout();
            this.pnlReportsTop.SuspendLayout();
            this.pnlReportsGrid.SuspendLayout();
            this.pnlChartsRow.SuspendLayout();
            this.pnlBarChartContainer.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chartSalesPerProduct)).BeginInit();
            this.pnlPieChartContainer.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chartExpenseBreakdown)).BeginInit();
            this.pnlCustomerSummary.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCustomerSummary)).BeginInit();
            this.pnlExpenses.SuspendLayout();
            this.pnlExpensesTop.SuspendLayout();
            this.pnlExpensesGrid.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvExpenseList)).BeginInit();
            this.pnlAddExpense.SuspendLayout();
            this.pnlActivityLog.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvActivityLog)).BeginInit();
            this.pnlAccountManagement.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAccounts)).BeginInit();
            this.pnlAddAccount.SuspendLayout();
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
            this.pnlSidebar.Controls.Add(this.btnReports);
            this.pnlSidebar.Controls.Add(this.btnExpenses);
            this.pnlSidebar.Controls.Add(this.btnActivityLog);
            this.pnlSidebar.Controls.Add(this.btnAccountManagement);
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
            // btnReports
            // 
            this.btnReports.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnReports.FlatAppearance.BorderSize = 0;
            this.btnReports.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReports.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnReports.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(143)))), ((int)(((byte)(168)))));
            this.btnReports.Location = new System.Drawing.Point(0, 124);
            this.btnReports.Name = "btnReports";
            this.btnReports.Padding = new System.Windows.Forms.Padding(15, 0, 0, 0);
            this.btnReports.Size = new System.Drawing.Size(220, 42);
            this.btnReports.TabIndex = 2;
            this.btnReports.Text = "📄  Reports";
            this.btnReports.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnReports.Click += new System.EventHandler(this.btnReports_Click);
            // 
            // btnExpenses
            // 
            this.btnExpenses.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnExpenses.FlatAppearance.BorderSize = 0;
            this.btnExpenses.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExpenses.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnExpenses.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(143)))), ((int)(((byte)(168)))));
            this.btnExpenses.Location = new System.Drawing.Point(0, 166);
            this.btnExpenses.Name = "btnExpenses";
            this.btnExpenses.Padding = new System.Windows.Forms.Padding(15, 0, 0, 0);
            this.btnExpenses.Size = new System.Drawing.Size(220, 42);
            this.btnExpenses.TabIndex = 3;
            this.btnExpenses.Text = "💰  Expenses";
            this.btnExpenses.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnExpenses.Click += new System.EventHandler(this.btnExpenses_Click);
            // 
            // btnActivityLog
            // 
            this.btnActivityLog.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnActivityLog.FlatAppearance.BorderSize = 0;
            this.btnActivityLog.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnActivityLog.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnActivityLog.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(143)))), ((int)(((byte)(168)))));
            this.btnActivityLog.Location = new System.Drawing.Point(0, 208);
            this.btnActivityLog.Name = "btnActivityLog";
            this.btnActivityLog.Padding = new System.Windows.Forms.Padding(15, 0, 0, 0);
            this.btnActivityLog.Size = new System.Drawing.Size(220, 42);
            this.btnActivityLog.TabIndex = 4;
            this.btnActivityLog.Text = "📋  Activity Log";
            this.btnActivityLog.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnActivityLog.Click += new System.EventHandler(this.btnActivityLog_Click);
            // 
            // btnAccountManagement
            // 
            this.btnAccountManagement.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAccountManagement.FlatAppearance.BorderSize = 0;
            this.btnAccountManagement.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAccountManagement.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnAccountManagement.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(143)))), ((int)(((byte)(168)))));
            this.btnAccountManagement.Location = new System.Drawing.Point(0, 250);
            this.btnAccountManagement.Name = "btnAccountManagement";
            this.btnAccountManagement.Padding = new System.Windows.Forms.Padding(15, 0, 0, 0);
            this.btnAccountManagement.Size = new System.Drawing.Size(220, 42);
            this.btnAccountManagement.TabIndex = 5;
            this.btnAccountManagement.Text = "👤  Accounts";
            this.btnAccountManagement.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnAccountManagement.Click += new System.EventHandler(this.btnAccountManagement_Click);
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
            this.pnlUserInfo.TabIndex = 6;
            // 
            // lblUsername
            // 
            this.lblUsername.AutoSize = true;
            this.lblUsername.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblUsername.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(234)))), ((int)(((byte)(240)))));
            this.lblUsername.Location = new System.Drawing.Point(12, 8);
            this.lblUsername.Name = "lblUsername";
            this.lblUsername.Size = new System.Drawing.Size(43, 15);
            this.lblUsername.TabIndex = 0;
            this.lblUsername.Text = "owner";
            // 
            // lblRole
            // 
            this.lblRole.AutoSize = true;
            this.lblRole.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblRole.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(143)))), ((int)(((byte)(168)))));
            this.lblRole.Location = new System.Drawing.Point(12, 24);
            this.lblRole.Name = "lblRole";
            this.lblRole.Size = new System.Drawing.Size(42, 13);
            this.lblRole.TabIndex = 1;
            this.lblRole.Text = "Owner";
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
            this.lblPageSubtitle.Size = new System.Drawing.Size(184, 13);
            this.lblPageSubtitle.TabIndex = 1;
            this.lblPageSubtitle.Text = "Overview of business performance";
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
            this.lblCard2Label.Size = new System.Drawing.Size(96, 13);
            this.lblCard2Label.TabIndex = 0;
            this.lblCard2Label.Text = "EXPENSES TODAY";
            // 
            // lblCard2Value
            // 
            this.lblCard2Value.AutoSize = true;
            this.lblCard2Value.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblCard2Value.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(234)))), ((int)(((byte)(240)))));
            this.lblCard2Value.Location = new System.Drawing.Point(12, 38);
            this.lblCard2Value.Name = "lblCard2Value";
            this.lblCard2Value.Size = new System.Drawing.Size(43, 32);
            this.lblCard2Value.TabIndex = 1;
            this.lblCard2Value.Text = "₱0";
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
            this.lblCard3Label.Size = new System.Drawing.Size(65, 13);
            this.lblCard3Label.TabIndex = 0;
            this.lblCard3Label.Text = "NET PROFIT";
            // 
            // lblCard3Value
            // 
            this.lblCard3Value.AutoSize = true;
            this.lblCard3Value.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblCard3Value.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(200)))), ((int)(((byte)(66)))));
            this.lblCard3Value.Location = new System.Drawing.Point(12, 38);
            this.lblCard3Value.Name = "lblCard3Value";
            this.lblCard3Value.Size = new System.Drawing.Size(43, 32);
            this.lblCard3Value.TabIndex = 1;
            this.lblCard3Value.Text = "₱0";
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
            this.lblCard4Label.Size = new System.Drawing.Size(112, 13);
            this.lblCard4Label.TabIndex = 0;
            this.lblCard4Label.Text = "MILLING SCHEDULES";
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
            // pnlRecentTrans
            // 
            this.pnlRecentTrans.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlRecentTrans.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(29)))), ((int)(((byte)(39)))));
            this.pnlRecentTrans.Controls.Add(this.lblRecentTransTitle);
            this.pnlRecentTrans.Controls.Add(this.lblRecentTransSub);
            this.pnlRecentTrans.Controls.Add(this.dgvRecentTrans);
            this.pnlRecentTrans.Location = new System.Drawing.Point(24, 140);
            this.pnlRecentTrans.Name = "pnlRecentTrans";
            this.pnlRecentTrans.Size = new System.Drawing.Size(820, 370);
            this.pnlRecentTrans.TabIndex = 4;
            // 
            // lblRecentTransTitle
            // 
            this.lblRecentTransTitle.AutoSize = true;
            this.lblRecentTransTitle.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold);
            this.lblRecentTransTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(200)))), ((int)(((byte)(66)))));
            this.lblRecentTransTitle.Location = new System.Drawing.Point(12, 14);
            this.lblRecentTransTitle.Name = "lblRecentTransTitle";
            this.lblRecentTransTitle.Size = new System.Drawing.Size(161, 13);
            this.lblRecentTransTitle.TabIndex = 0;
            this.lblRecentTransTitle.Text = "RECENT MILLING SCHEDULES";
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
            this.dgvRecentTrans.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvRecentTrans.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(29)))), ((int)(((byte)(39)))));
            this.dgvRecentTrans.BorderStyle = System.Windows.Forms.BorderStyle.None;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(38)))), ((int)(((byte)(58)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Segoe UI", 9F);
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(143)))), ((int)(((byte)(168)))));
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(42)))), ((int)(((byte)(60)))));
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(234)))), ((int)(((byte)(240)))));
            this.dgvRecentTrans.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(29)))), ((int)(((byte)(39)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 9F);
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(234)))), ((int)(((byte)(240)))));
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(42)))), ((int)(((byte)(60)))));
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(234)))), ((int)(((byte)(240)))));
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvRecentTrans.DefaultCellStyle = dataGridViewCellStyle2;
            this.dgvRecentTrans.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(51)))), ((int)(((byte)(71)))));
            this.dgvRecentTrans.Location = new System.Drawing.Point(12, 58);
            this.dgvRecentTrans.Name = "dgvRecentTrans";
            this.dgvRecentTrans.ReadOnly = true;
            this.dgvRecentTrans.RowHeadersVisible = false;
            this.dgvRecentTrans.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvRecentTrans.Size = new System.Drawing.Size(796, 295);
            this.dgvRecentTrans.TabIndex = 2;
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
            this.pnlReports.TabIndex = 4;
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
            this.lblReportsTitle.Size = new System.Drawing.Size(230, 19);
            this.lblReportsTitle.TabIndex = 0;
            this.lblReportsTitle.Text = "Sales, Profit & Customer Summary";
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
            this.pnlReportsGrid.Controls.Add(this.pnlChartsRow);
            this.pnlReportsGrid.Controls.Add(this.pnlCustomerSummary);
            this.pnlReportsGrid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlReportsGrid.Location = new System.Drawing.Point(0, 0);
            this.pnlReportsGrid.Name = "pnlReportsGrid";
            this.pnlReportsGrid.Padding = new System.Windows.Forms.Padding(20, 10, 20, 20);
            this.pnlReportsGrid.Size = new System.Drawing.Size(864, 532);
            this.pnlReportsGrid.TabIndex = 1;
            // 
            // pnlChartsRow
            // 
            this.pnlChartsRow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(17)))), ((int)(((byte)(23)))));
            this.pnlChartsRow.Controls.Add(this.pnlBarChartContainer);
            this.pnlChartsRow.Controls.Add(this.pnlPieChartContainer);
            this.pnlChartsRow.Location = new System.Drawing.Point(20, 10);
            this.pnlChartsRow.Name = "pnlChartsRow";
            this.pnlChartsRow.Size = new System.Drawing.Size(810, 270);
            this.pnlChartsRow.TabIndex = 0;
            // 
            // pnlBarChartContainer
            // 
            this.pnlBarChartContainer.AutoScroll = true;
            this.pnlBarChartContainer.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(29)))), ((int)(((byte)(39)))));
            this.pnlBarChartContainer.Controls.Add(this.lblBarChartTitle);
            this.pnlBarChartContainer.Controls.Add(this.chartSalesPerProduct);
            this.pnlBarChartContainer.Location = new System.Drawing.Point(0, 0);
            this.pnlBarChartContainer.Name = "pnlBarChartContainer";
            this.pnlBarChartContainer.Size = new System.Drawing.Size(395, 270);
            this.pnlBarChartContainer.TabIndex = 0;
            // 
            // lblBarChartTitle
            // 
            this.lblBarChartTitle.AutoSize = true;
            this.lblBarChartTitle.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold);
            this.lblBarChartTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(200)))), ((int)(((byte)(66)))));
            this.lblBarChartTitle.Location = new System.Drawing.Point(12, 10);
            this.lblBarChartTitle.Name = "lblBarChartTitle";
            this.lblBarChartTitle.Size = new System.Drawing.Size(116, 13);
            this.lblBarChartTitle.TabIndex = 0;
            this.lblBarChartTitle.Text = "SALES PER PRODUCT";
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
            this.chartSalesPerProduct.Location = new System.Drawing.Point(5, 30);
            this.chartSalesPerProduct.Name = "chartSalesPerProduct";
            this.chartSalesPerProduct.Size = new System.Drawing.Size(385, 232);
            this.chartSalesPerProduct.TabIndex = 1;
            // 
            // pnlPieChartContainer
            // 
            this.pnlPieChartContainer.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(29)))), ((int)(((byte)(39)))));
            this.pnlPieChartContainer.Controls.Add(this.lblPieChartTitle);
            this.pnlPieChartContainer.Controls.Add(this.chartExpenseBreakdown);
            this.pnlPieChartContainer.Location = new System.Drawing.Point(415, 0);
            this.pnlPieChartContainer.Name = "pnlPieChartContainer";
            this.pnlPieChartContainer.Size = new System.Drawing.Size(395, 270);
            this.pnlPieChartContainer.TabIndex = 1;
            // 
            // lblPieChartTitle
            // 
            this.lblPieChartTitle.AutoSize = true;
            this.lblPieChartTitle.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold);
            this.lblPieChartTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(200)))), ((int)(((byte)(66)))));
            this.lblPieChartTitle.Location = new System.Drawing.Point(12, 10);
            this.lblPieChartTitle.Name = "lblPieChartTitle";
            this.lblPieChartTitle.Size = new System.Drawing.Size(128, 13);
            this.lblPieChartTitle.TabIndex = 0;
            this.lblPieChartTitle.Text = "EXPENSE BREAKDOWN";
            // 
            // chartExpenseBreakdown
            // 
            this.chartExpenseBreakdown.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(29)))), ((int)(((byte)(39)))));
            chartArea2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(29)))), ((int)(((byte)(39)))));
            chartArea2.Name = "ChartArea1";
            this.chartExpenseBreakdown.ChartAreas.Add(chartArea2);
            legend2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(29)))), ((int)(((byte)(39)))));
            legend2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(234)))), ((int)(((byte)(240)))));
            legend2.Name = "Legend1";
            this.chartExpenseBreakdown.Legends.Add(legend2);
            this.chartExpenseBreakdown.Location = new System.Drawing.Point(5, 30);
            this.chartExpenseBreakdown.Name = "chartExpenseBreakdown";
            this.chartExpenseBreakdown.Size = new System.Drawing.Size(385, 232);
            this.chartExpenseBreakdown.TabIndex = 1;
            // 
            // pnlCustomerSummary
            // 
            this.pnlCustomerSummary.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(29)))), ((int)(((byte)(39)))));
            this.pnlCustomerSummary.Controls.Add(this.lblCustomerTitle);
            this.pnlCustomerSummary.Controls.Add(this.dgvCustomerSummary);
            this.pnlCustomerSummary.Location = new System.Drawing.Point(20, 295);
            this.pnlCustomerSummary.Name = "pnlCustomerSummary";
            this.pnlCustomerSummary.Size = new System.Drawing.Size(810, 195);
            this.pnlCustomerSummary.TabIndex = 1;
            // 
            // lblCustomerTitle
            // 
            this.lblCustomerTitle.AutoSize = true;
            this.lblCustomerTitle.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold);
            this.lblCustomerTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(200)))), ((int)(((byte)(66)))));
            this.lblCustomerTitle.Location = new System.Drawing.Point(12, 10);
            this.lblCustomerTitle.Name = "lblCustomerTitle";
            this.lblCustomerTitle.Size = new System.Drawing.Size(127, 13);
            this.lblCustomerTitle.TabIndex = 0;
            this.lblCustomerTitle.Text = "CUSTOMER SUMMARY";
            // 
            // dgvCustomerSummary
            // 
            this.dgvCustomerSummary.AllowUserToAddRows = false;
            this.dgvCustomerSummary.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvCustomerSummary.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(29)))), ((int)(((byte)(39)))));
            this.dgvCustomerSummary.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvCustomerSummary.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvCustomerSummary.DefaultCellStyle = dataGridViewCellStyle2;
            this.dgvCustomerSummary.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(51)))), ((int)(((byte)(71)))));
            this.dgvCustomerSummary.Location = new System.Drawing.Point(12, 32);
            this.dgvCustomerSummary.Name = "dgvCustomerSummary";
            this.dgvCustomerSummary.ReadOnly = true;
            this.dgvCustomerSummary.RowHeadersVisible = false;
            this.dgvCustomerSummary.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvCustomerSummary.Size = new System.Drawing.Size(786, 150);
            this.dgvCustomerSummary.TabIndex = 1;
            // 
            // pnlExpenses
            // 
            this.pnlExpenses.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(17)))), ((int)(((byte)(23)))));
            this.pnlExpenses.Controls.Add(this.pnlExpensesTop);
            this.pnlExpenses.Controls.Add(this.pnlExpensesGrid);
            this.pnlExpenses.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlExpenses.Location = new System.Drawing.Point(220, 89);
            this.pnlExpenses.Name = "pnlExpenses";
            this.pnlExpenses.Size = new System.Drawing.Size(864, 532);
            this.pnlExpenses.TabIndex = 5;
            this.pnlExpenses.Visible = false;
            // 
            // pnlExpensesTop
            // 
            this.pnlExpensesTop.Controls.Add(this.btnAddExpenseOpen);
            this.pnlExpensesTop.Controls.Add(this.lblExpenseCount);
            this.pnlExpensesTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlExpensesTop.Location = new System.Drawing.Point(0, 0);
            this.pnlExpensesTop.Name = "pnlExpensesTop";
            this.pnlExpensesTop.Size = new System.Drawing.Size(864, 60);
            this.pnlExpensesTop.TabIndex = 0;
            // 
            // btnAddExpenseOpen
            // 
            this.btnAddExpenseOpen.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(200)))), ((int)(((byte)(66)))));
            this.btnAddExpenseOpen.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAddExpenseOpen.FlatAppearance.BorderSize = 0;
            this.btnAddExpenseOpen.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddExpenseOpen.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnAddExpenseOpen.ForeColor = System.Drawing.Color.Black;
            this.btnAddExpenseOpen.Location = new System.Drawing.Point(20, 12);
            this.btnAddExpenseOpen.Name = "btnAddExpenseOpen";
            this.btnAddExpenseOpen.Size = new System.Drawing.Size(140, 36);
            this.btnAddExpenseOpen.TabIndex = 0;
            this.btnAddExpenseOpen.Text = "+ Add Expense";
            this.btnAddExpenseOpen.UseVisualStyleBackColor = false;
            this.btnAddExpenseOpen.Click += new System.EventHandler(this.btnAddExpenseOpen_Click);
            // 
            // lblExpenseCount
            // 
            this.lblExpenseCount.AutoSize = true;
            this.lblExpenseCount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(143)))), ((int)(((byte)(168)))));
            this.lblExpenseCount.Location = new System.Drawing.Point(175, 22);
            this.lblExpenseCount.Name = "lblExpenseCount";
            this.lblExpenseCount.Size = new System.Drawing.Size(117, 15);
            this.lblExpenseCount.TabIndex = 1;
            this.lblExpenseCount.Text = "Total Expenses: ₱0.00";
            // 
            // pnlExpensesGrid
            // 
            this.pnlExpensesGrid.Controls.Add(this.dgvExpenseList);
            this.pnlExpensesGrid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlExpensesGrid.Location = new System.Drawing.Point(0, 0);
            this.pnlExpensesGrid.Name = "pnlExpensesGrid";
            this.pnlExpensesGrid.Padding = new System.Windows.Forms.Padding(20, 10, 20, 20);
            this.pnlExpensesGrid.Size = new System.Drawing.Size(864, 532);
            this.pnlExpensesGrid.TabIndex = 1;
            // 
            // dgvExpenseList
            // 
            this.dgvExpenseList.AllowUserToAddRows = false;
            this.dgvExpenseList.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(29)))), ((int)(((byte)(39)))));
            this.dgvExpenseList.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvExpenseList.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvExpenseList.DefaultCellStyle = dataGridViewCellStyle2;
            this.dgvExpenseList.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvExpenseList.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(51)))), ((int)(((byte)(71)))));
            this.dgvExpenseList.Location = new System.Drawing.Point(20, 10);
            this.dgvExpenseList.Name = "dgvExpenseList";
            this.dgvExpenseList.ReadOnly = true;
            this.dgvExpenseList.RowHeadersVisible = false;
            this.dgvExpenseList.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvExpenseList.Size = new System.Drawing.Size(824, 502);
            this.dgvExpenseList.TabIndex = 0;
            // 
            // pnlAddExpense
            // 
            this.pnlAddExpense.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(38)))), ((int)(((byte)(58)))));
            this.pnlAddExpense.Controls.Add(this.lblAddExpenseTitle);
            this.pnlAddExpense.Controls.Add(this.lblExpCycle);
            this.pnlAddExpense.Controls.Add(this.cmbExpenseCycle);
            this.pnlAddExpense.Controls.Add(this.lblExpType);
            this.pnlAddExpense.Controls.Add(this.cmbExpenseType);
            this.pnlAddExpense.Controls.Add(this.lblExpDate);
            this.pnlAddExpense.Controls.Add(this.dtpExpenseDate);
            this.pnlAddExpense.Controls.Add(this.lblExpAmount);
            this.pnlAddExpense.Controls.Add(this.txtExpenseAmount);
            this.pnlAddExpense.Controls.Add(this.lblExpNotes);
            this.pnlAddExpense.Controls.Add(this.txtExpenseNotes);
            this.pnlAddExpense.Controls.Add(this.btnSaveExpense);
            this.pnlAddExpense.Controls.Add(this.btnCancelExpense);
            this.pnlAddExpense.Location = new System.Drawing.Point(322, 89);
            this.pnlAddExpense.Name = "pnlAddExpense";
            this.pnlAddExpense.Size = new System.Drawing.Size(440, 420);
            this.pnlAddExpense.TabIndex = 8;
            this.pnlAddExpense.Visible = false;
            // 
            // lblAddExpenseTitle
            // 
            this.lblAddExpenseTitle.AutoSize = true;
            this.lblAddExpenseTitle.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblAddExpenseTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(200)))), ((int)(((byte)(66)))));
            this.lblAddExpenseTitle.Location = new System.Drawing.Point(20, 20);
            this.lblAddExpenseTitle.Name = "lblAddExpenseTitle";
            this.lblAddExpenseTitle.Size = new System.Drawing.Size(114, 20);
            this.lblAddExpenseTitle.TabIndex = 0;
            this.lblAddExpenseTitle.Text = "+ Add Expense";
            // 
            // lblExpCycle
            // 
            this.lblExpCycle.AutoSize = true;
            this.lblExpCycle.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.lblExpCycle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(143)))), ((int)(((byte)(168)))));
            this.lblExpCycle.Location = new System.Drawing.Point(20, 60);
            this.lblExpCycle.Name = "lblExpCycle";
            this.lblExpCycle.Size = new System.Drawing.Size(89, 13);
            this.lblExpCycle.TabIndex = 1;
            this.lblExpCycle.Text = "MILLING CYCLE";
            // 
            // cmbExpenseCycle
            // 
            this.cmbExpenseCycle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(29)))), ((int)(((byte)(39)))));
            this.cmbExpenseCycle.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbExpenseCycle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(234)))), ((int)(((byte)(240)))));
            this.cmbExpenseCycle.Location = new System.Drawing.Point(20, 78);
            this.cmbExpenseCycle.Name = "cmbExpenseCycle";
            this.cmbExpenseCycle.Size = new System.Drawing.Size(400, 23);
            this.cmbExpenseCycle.TabIndex = 2;
            // 
            // lblExpType
            // 
            this.lblExpType.AutoSize = true;
            this.lblExpType.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.lblExpType.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(143)))), ((int)(((byte)(168)))));
            this.lblExpType.Location = new System.Drawing.Point(20, 116);
            this.lblExpType.Name = "lblExpType";
            this.lblExpType.Size = new System.Drawing.Size(83, 13);
            this.lblExpType.TabIndex = 3;
            this.lblExpType.Text = "EXPENSE TYPE";
            // 
            // cmbExpenseType
            // 
            this.cmbExpenseType.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(29)))), ((int)(((byte)(39)))));
            this.cmbExpenseType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbExpenseType.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(234)))), ((int)(((byte)(240)))));
            this.cmbExpenseType.Items.AddRange(new object[] { "Hand Fee", "Cargo Fee" });
            this.cmbExpenseType.Location = new System.Drawing.Point(20, 134);
            this.cmbExpenseType.Name = "cmbExpenseType";
            this.cmbExpenseType.Size = new System.Drawing.Size(400, 23);
            this.cmbExpenseType.TabIndex = 4;
            // 
            // lblExpDate
            // 
            this.lblExpDate.AutoSize = true;
            this.lblExpDate.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.lblExpDate.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(143)))), ((int)(((byte)(168)))));
            this.lblExpDate.Location = new System.Drawing.Point(20, 172);
            this.lblExpDate.Name = "lblExpDate";
            this.lblExpDate.Size = new System.Drawing.Size(34, 13);
            this.lblExpDate.TabIndex = 5;
            this.lblExpDate.Text = "DATE";
            // 
            // dtpExpenseDate
            // 
            this.dtpExpenseDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpExpenseDate.Location = new System.Drawing.Point(20, 190);
            this.dtpExpenseDate.Name = "dtpExpenseDate";
            this.dtpExpenseDate.Size = new System.Drawing.Size(190, 23);
            this.dtpExpenseDate.TabIndex = 6;
            // 
            // lblExpAmount
            // 
            this.lblExpAmount.AutoSize = true;
            this.lblExpAmount.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.lblExpAmount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(143)))), ((int)(((byte)(168)))));
            this.lblExpAmount.Location = new System.Drawing.Point(230, 172);
            this.lblExpAmount.Name = "lblExpAmount";
            this.lblExpAmount.Size = new System.Drawing.Size(75, 13);
            this.lblExpAmount.TabIndex = 7;
            this.lblExpAmount.Text = "AMOUNT (₱)";
            // 
            // txtExpenseAmount
            // 
            this.txtExpenseAmount.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(29)))), ((int)(((byte)(39)))));
            this.txtExpenseAmount.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtExpenseAmount.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtExpenseAmount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(234)))), ((int)(((byte)(240)))));
            this.txtExpenseAmount.Location = new System.Drawing.Point(230, 190);
            this.txtExpenseAmount.Name = "txtExpenseAmount";
            this.txtExpenseAmount.Size = new System.Drawing.Size(190, 18);
            this.txtExpenseAmount.TabIndex = 8;
            // 
            // lblExpNotes
            // 
            this.lblExpNotes.AutoSize = true;
            this.lblExpNotes.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.lblExpNotes.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(143)))), ((int)(((byte)(168)))));
            this.lblExpNotes.Location = new System.Drawing.Point(20, 228);
            this.lblExpNotes.Name = "lblExpNotes";
            this.lblExpNotes.Size = new System.Drawing.Size(97, 13);
            this.lblExpNotes.TabIndex = 9;
            this.lblExpNotes.Text = "NOTES (optional)";
            // 
            // txtExpenseNotes
            // 
            this.txtExpenseNotes.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(29)))), ((int)(((byte)(39)))));
            this.txtExpenseNotes.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtExpenseNotes.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtExpenseNotes.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(234)))), ((int)(((byte)(240)))));
            this.txtExpenseNotes.Location = new System.Drawing.Point(20, 246);
            this.txtExpenseNotes.Name = "txtExpenseNotes";
            this.txtExpenseNotes.Size = new System.Drawing.Size(400, 18);
            this.txtExpenseNotes.TabIndex = 10;
            // 
            // btnSaveExpense
            // 
            this.btnSaveExpense.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(200)))), ((int)(((byte)(66)))));
            this.btnSaveExpense.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSaveExpense.FlatAppearance.BorderSize = 0;
            this.btnSaveExpense.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSaveExpense.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnSaveExpense.ForeColor = System.Drawing.Color.Black;
            this.btnSaveExpense.Location = new System.Drawing.Point(20, 350);
            this.btnSaveExpense.Name = "btnSaveExpense";
            this.btnSaveExpense.Size = new System.Drawing.Size(180, 36);
            this.btnSaveExpense.TabIndex = 11;
            this.btnSaveExpense.Text = "Save Expense";
            this.btnSaveExpense.UseVisualStyleBackColor = false;
            this.btnSaveExpense.Click += new System.EventHandler(this.btnSaveExpense_Click);
            // 
            // btnCancelExpense
            // 
            this.btnCancelExpense.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(29)))), ((int)(((byte)(39)))));
            this.btnCancelExpense.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCancelExpense.FlatAppearance.BorderSize = 0;
            this.btnCancelExpense.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancelExpense.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(234)))), ((int)(((byte)(240)))));
            this.btnCancelExpense.Location = new System.Drawing.Point(220, 350);
            this.btnCancelExpense.Name = "btnCancelExpense";
            this.btnCancelExpense.Size = new System.Drawing.Size(180, 36);
            this.btnCancelExpense.TabIndex = 12;
            this.btnCancelExpense.Text = "Cancel";
            this.btnCancelExpense.UseVisualStyleBackColor = false;
            this.btnCancelExpense.Click += new System.EventHandler(this.btnCancelExpense_Click);
            // 
            // pnlActivityLog
            // 
            this.pnlActivityLog.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(17)))), ((int)(((byte)(23)))));
            this.pnlActivityLog.Controls.Add(this.lblActivityLogTitle);
            this.pnlActivityLog.Controls.Add(this.lblActivityLogCount);
            this.pnlActivityLog.Controls.Add(this.dgvActivityLog);
            this.pnlActivityLog.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlActivityLog.Location = new System.Drawing.Point(220, 89);
            this.pnlActivityLog.Name = "pnlActivityLog";
            this.pnlActivityLog.Size = new System.Drawing.Size(864, 532);
            this.pnlActivityLog.TabIndex = 6;
            this.pnlActivityLog.Visible = false;
            // 
            // lblActivityLogTitle
            // 
            this.lblActivityLogTitle.AutoSize = true;
            this.lblActivityLogTitle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblActivityLogTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(234)))), ((int)(((byte)(240)))));
            this.lblActivityLogTitle.Location = new System.Drawing.Point(20, 18);
            this.lblActivityLogTitle.Name = "lblActivityLogTitle";
            this.lblActivityLogTitle.Size = new System.Drawing.Size(141, 19);
            this.lblActivityLogTitle.TabIndex = 0;
            this.lblActivityLogTitle.Text = "System Activity Log";
            // 
            // lblActivityLogCount
            // 
            this.lblActivityLogCount.AutoSize = true;
            this.lblActivityLogCount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(143)))), ((int)(((byte)(168)))));
            this.lblActivityLogCount.Location = new System.Drawing.Point(20, 45);
            this.lblActivityLogCount.Name = "lblActivityLogCount";
            this.lblActivityLogCount.Size = new System.Drawing.Size(96, 15);
            this.lblActivityLogCount.TabIndex = 1;
            this.lblActivityLogCount.Text = "Total Activities: 0";
            // 
            // dgvActivityLog
            // 
            this.dgvActivityLog.AllowUserToAddRows = false;
            this.dgvActivityLog.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvActivityLog.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(29)))), ((int)(((byte)(39)))));
            this.dgvActivityLog.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvActivityLog.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvActivityLog.DefaultCellStyle = dataGridViewCellStyle2;
            this.dgvActivityLog.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(51)))), ((int)(((byte)(71)))));
            this.dgvActivityLog.Location = new System.Drawing.Point(20, 70);
            this.dgvActivityLog.Name = "dgvActivityLog";
            this.dgvActivityLog.ReadOnly = true;
            this.dgvActivityLog.RowHeadersVisible = false;
            this.dgvActivityLog.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvActivityLog.Size = new System.Drawing.Size(824, 445);
            this.dgvActivityLog.TabIndex = 2;
            // 
            // pnlAccountManagement
            // 
            this.pnlAccountManagement.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(17)))), ((int)(((byte)(23)))));
            this.pnlAccountManagement.Controls.Add(this.lblAccountMgmtTitle);
            this.pnlAccountManagement.Controls.Add(this.lblAccountCount);
            this.pnlAccountManagement.Controls.Add(this.btnAddAccount);
            this.pnlAccountManagement.Controls.Add(this.dgvAccounts);
            this.pnlAccountManagement.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlAccountManagement.Location = new System.Drawing.Point(220, 89);
            this.pnlAccountManagement.Name = "pnlAccountManagement";
            this.pnlAccountManagement.Size = new System.Drawing.Size(864, 532);
            this.pnlAccountManagement.TabIndex = 7;
            this.pnlAccountManagement.Visible = false;
            // 
            // lblAccountMgmtTitle
            // 
            this.lblAccountMgmtTitle.AutoSize = true;
            this.lblAccountMgmtTitle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblAccountMgmtTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(234)))), ((int)(((byte)(240)))));
            this.lblAccountMgmtTitle.Location = new System.Drawing.Point(20, 18);
            this.lblAccountMgmtTitle.Name = "lblAccountMgmtTitle";
            this.lblAccountMgmtTitle.Size = new System.Drawing.Size(155, 19);
            this.lblAccountMgmtTitle.TabIndex = 0;
            this.lblAccountMgmtTitle.Text = "Account Management";
            // 
            // lblAccountCount
            // 
            this.lblAccountCount.AutoSize = true;
            this.lblAccountCount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(143)))), ((int)(((byte)(168)))));
            this.lblAccountCount.Location = new System.Drawing.Point(20, 45);
            this.lblAccountCount.Name = "lblAccountCount";
            this.lblAccountCount.Size = new System.Drawing.Size(98, 15);
            this.lblAccountCount.TabIndex = 1;
            this.lblAccountCount.Text = "Total Accounts: 0";
            // 
            // btnAddAccount
            // 
            this.btnAddAccount.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(200)))), ((int)(((byte)(66)))));
            this.btnAddAccount.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAddAccount.FlatAppearance.BorderSize = 0;
            this.btnAddAccount.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddAccount.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnAddAccount.ForeColor = System.Drawing.Color.Black;
            this.btnAddAccount.Location = new System.Drawing.Point(700, 30);
            this.btnAddAccount.Name = "btnAddAccount";
            this.btnAddAccount.Size = new System.Drawing.Size(140, 36);
            this.btnAddAccount.TabIndex = 2;
            this.btnAddAccount.Text = "+ Add Account";
            this.btnAddAccount.UseVisualStyleBackColor = false;
            this.btnAddAccount.Click += new System.EventHandler(this.btnAddAccount_Click);
            // 
            // dgvAccounts
            // 
            this.dgvAccounts.AllowUserToAddRows = false;
            this.dgvAccounts.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvAccounts.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(29)))), ((int)(((byte)(39)))));
            this.dgvAccounts.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvAccounts.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvAccounts.DefaultCellStyle = dataGridViewCellStyle2;
            this.dgvAccounts.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(51)))), ((int)(((byte)(71)))));
            this.dgvAccounts.Location = new System.Drawing.Point(20, 78);
            this.dgvAccounts.Name = "dgvAccounts";
            this.dgvAccounts.RowHeadersVisible = false;
            this.dgvAccounts.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvAccounts.Size = new System.Drawing.Size(824, 435);
            this.dgvAccounts.TabIndex = 3;
            // 
            // pnlAddAccount — updated with FullName field, all controls properly spaced
            // 
            this.pnlAddAccount.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(38)))), ((int)(((byte)(58)))));
            this.pnlAddAccount.Controls.Add(this.lblAddAccountTitle);
            this.pnlAddAccount.Controls.Add(this.lblAccUsername);
            this.pnlAddAccount.Controls.Add(this.txtAccUsername);
            this.pnlAddAccount.Controls.Add(this.lblAccFullName);
            this.pnlAddAccount.Controls.Add(this.txtAccFullName);
            this.pnlAddAccount.Controls.Add(this.lblAccPassword);
            this.pnlAddAccount.Controls.Add(this.txtAccPassword);
            this.pnlAddAccount.Controls.Add(this.lblAccRole);
            this.pnlAddAccount.Controls.Add(this.cmbAccRole);
            this.pnlAddAccount.Controls.Add(this.btnSaveAccount);
            this.pnlAddAccount.Controls.Add(this.btnCancelAccount);
            this.pnlAddAccount.Location = new System.Drawing.Point(322, 150);
            this.pnlAddAccount.Name = "pnlAddAccount";
            this.pnlAddAccount.Size = new System.Drawing.Size(440, 370);
            this.pnlAddAccount.TabIndex = 10;
            this.pnlAddAccount.Visible = false;
            // 
            // lblAddAccountTitle
            // 
            this.lblAddAccountTitle.AutoSize = true;
            this.lblAddAccountTitle.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblAddAccountTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(200)))), ((int)(((byte)(66)))));
            this.lblAddAccountTitle.Location = new System.Drawing.Point(20, 20);
            this.lblAddAccountTitle.Name = "lblAddAccountTitle";
            this.lblAddAccountTitle.Size = new System.Drawing.Size(115, 20);
            this.lblAddAccountTitle.TabIndex = 0;
            this.lblAddAccountTitle.Text = "+ Add Account";
            // 
            // lblAccUsername
            // 
            this.lblAccUsername.AutoSize = true;
            this.lblAccUsername.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.lblAccUsername.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(143)))), ((int)(((byte)(168)))));
            this.lblAccUsername.Location = new System.Drawing.Point(20, 58);
            this.lblAccUsername.Name = "lblAccUsername";
            this.lblAccUsername.Size = new System.Drawing.Size(68, 13);
            this.lblAccUsername.TabIndex = 1;
            this.lblAccUsername.Text = "USERNAME";
            // 
            // txtAccUsername
            // 
            this.txtAccUsername.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(29)))), ((int)(((byte)(39)))));
            this.txtAccUsername.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtAccUsername.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtAccUsername.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(234)))), ((int)(((byte)(240)))));
            this.txtAccUsername.Location = new System.Drawing.Point(20, 76);
            this.txtAccUsername.Name = "txtAccUsername";
            this.txtAccUsername.Size = new System.Drawing.Size(400, 18);
            this.txtAccUsername.TabIndex = 2;
            // 
            // lblAccFullName
            // 
            this.lblAccFullName.AutoSize = true;
            this.lblAccFullName.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.lblAccFullName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(143)))), ((int)(((byte)(168)))));
            this.lblAccFullName.Location = new System.Drawing.Point(20, 106);
            this.lblAccFullName.Name = "lblAccFullName";
            this.lblAccFullName.Size = new System.Drawing.Size(65, 13);
            this.lblAccFullName.TabIndex = 3;
            this.lblAccFullName.Text = "FULL NAME";
            // 
            // txtAccFullName
            // 
            this.txtAccFullName.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(29)))), ((int)(((byte)(39)))));
            this.txtAccFullName.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtAccFullName.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtAccFullName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(234)))), ((int)(((byte)(240)))));
            this.txtAccFullName.Location = new System.Drawing.Point(20, 124);
            this.txtAccFullName.Name = "txtAccFullName";
            this.txtAccFullName.Size = new System.Drawing.Size(400, 18);
            this.txtAccFullName.TabIndex = 4;
            // 
            // lblAccPassword
            // 
            this.lblAccPassword.AutoSize = true;
            this.lblAccPassword.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.lblAccPassword.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(143)))), ((int)(((byte)(168)))));
            this.lblAccPassword.Location = new System.Drawing.Point(20, 156);
            this.lblAccPassword.Name = "lblAccPassword";
            this.lblAccPassword.Size = new System.Drawing.Size(67, 13);
            this.lblAccPassword.TabIndex = 5;
            this.lblAccPassword.Text = "PASSWORD";
            // 
            // txtAccPassword
            // 
            this.txtAccPassword.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(29)))), ((int)(((byte)(39)))));
            this.txtAccPassword.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtAccPassword.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtAccPassword.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(234)))), ((int)(((byte)(240)))));
            this.txtAccPassword.Location = new System.Drawing.Point(20, 174);
            this.txtAccPassword.Name = "txtAccPassword";
            this.txtAccPassword.Size = new System.Drawing.Size(400, 18);
            this.txtAccPassword.TabIndex = 6;
            // 
            // lblAccRole
            // 
            this.lblAccRole.AutoSize = true;
            this.lblAccRole.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.lblAccRole.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(143)))), ((int)(((byte)(168)))));
            this.lblAccRole.Location = new System.Drawing.Point(20, 208);
            this.lblAccRole.Name = "lblAccRole";
            this.lblAccRole.Size = new System.Drawing.Size(34, 13);
            this.lblAccRole.TabIndex = 7;
            this.lblAccRole.Text = "ROLE";
            // 
            // cmbAccRole
            // 
            this.cmbAccRole.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(29)))), ((int)(((byte)(39)))));
            this.cmbAccRole.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbAccRole.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(234)))), ((int)(((byte)(240)))));
            this.cmbAccRole.Items.AddRange(new object[] { "Staff", "Secretary" });
            this.cmbAccRole.Location = new System.Drawing.Point(20, 226);
            this.cmbAccRole.Name = "cmbAccRole";
            this.cmbAccRole.Size = new System.Drawing.Size(400, 23);
            this.cmbAccRole.TabIndex = 8;
            // 
            // btnSaveAccount
            // 
            this.btnSaveAccount.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(200)))), ((int)(((byte)(66)))));
            this.btnSaveAccount.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSaveAccount.FlatAppearance.BorderSize = 0;
            this.btnSaveAccount.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSaveAccount.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnSaveAccount.ForeColor = System.Drawing.Color.Black;
            this.btnSaveAccount.Location = new System.Drawing.Point(20, 296);
            this.btnSaveAccount.Name = "btnSaveAccount";
            this.btnSaveAccount.Size = new System.Drawing.Size(180, 36);
            this.btnSaveAccount.TabIndex = 9;
            this.btnSaveAccount.Text = "Save Account";
            this.btnSaveAccount.UseVisualStyleBackColor = false;
            this.btnSaveAccount.Click += new System.EventHandler(this.btnSaveAccount_Click);
            // 
            // btnCancelAccount
            // 
            this.btnCancelAccount.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(29)))), ((int)(((byte)(39)))));
            this.btnCancelAccount.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCancelAccount.FlatAppearance.BorderSize = 0;
            this.btnCancelAccount.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancelAccount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(234)))), ((int)(((byte)(240)))));
            this.btnCancelAccount.Location = new System.Drawing.Point(220, 296);
            this.btnCancelAccount.Name = "btnCancelAccount";
            this.btnCancelAccount.Size = new System.Drawing.Size(180, 36);
            this.btnCancelAccount.TabIndex = 10;
            this.btnCancelAccount.Text = "Cancel";
            this.btnCancelAccount.UseVisualStyleBackColor = false;
            this.btnCancelAccount.Click += new System.EventHandler(this.btnCancelAccount_Click);
            // 
            // clockTimer
            // 
            this.clockTimer.Interval = 1000;
            this.clockTimer.Tick += new System.EventHandler(this.clockTimer_Tick);
            // 
            // OwnerForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(17)))), ((int)(((byte)(23)))));
            this.ClientSize = new System.Drawing.Size(1084, 621);
            this.Controls.Add(this.pnlDashboard);
            this.Controls.Add(this.pnlReports);
            this.Controls.Add(this.pnlExpenses);
            this.Controls.Add(this.pnlActivityLog);
            this.Controls.Add(this.pnlAccountManagement);
            this.Controls.Add(this.pnlTopBar);
            this.Controls.Add(this.pnlSidebar);
            this.Controls.Add(this.pnlTitleBar);
            this.Controls.Add(this.pnlAddExpense);
            this.Controls.Add(this.pnlAddAccount);
            this.Controls.Add(this.pnlLogoutConfirm);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.Name = "OwnerForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "RiceFlow: Integrated POS and Stock Management System";
            this.Load += new System.EventHandler(this.OwnerForm_Load);
            this.Resize += new System.EventHandler(this.OwnerForm_Resize);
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
            this.pnlRecentTrans.ResumeLayout(false);
            this.pnlRecentTrans.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRecentTrans)).EndInit();
            this.pnlReports.ResumeLayout(false);
            this.pnlReportsTop.ResumeLayout(false);
            this.pnlReportsTop.PerformLayout();
            this.pnlReportsGrid.ResumeLayout(false);
            this.pnlChartsRow.ResumeLayout(false);
            this.pnlBarChartContainer.ResumeLayout(false);
            this.pnlBarChartContainer.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chartSalesPerProduct)).EndInit();
            this.pnlPieChartContainer.ResumeLayout(false);
            this.pnlPieChartContainer.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chartExpenseBreakdown)).EndInit();
            this.pnlCustomerSummary.ResumeLayout(false);
            this.pnlCustomerSummary.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCustomerSummary)).EndInit();
            this.pnlExpenses.ResumeLayout(false);
            this.pnlExpensesTop.ResumeLayout(false);
            this.pnlExpensesTop.PerformLayout();
            this.pnlExpensesGrid.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvExpenseList)).EndInit();
            this.pnlAddExpense.ResumeLayout(false);
            this.pnlAddExpense.PerformLayout();
            this.pnlActivityLog.ResumeLayout(false);
            this.pnlActivityLog.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvActivityLog)).EndInit();
            this.pnlAccountManagement.ResumeLayout(false);
            this.pnlAccountManagement.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAccounts)).EndInit();
            this.pnlAddAccount.ResumeLayout(false);
            this.pnlAddAccount.PerformLayout();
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
        private System.Windows.Forms.Button btnReports;
        private System.Windows.Forms.Button btnExpenses;
        private System.Windows.Forms.Button btnActivityLog;
        private System.Windows.Forms.Button btnAccountManagement;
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
        private System.Windows.Forms.Panel pnlRecentTrans;
        private System.Windows.Forms.Label lblRecentTransTitle;
        private System.Windows.Forms.Label lblRecentTransSub;
        private System.Windows.Forms.DataGridView dgvRecentTrans;
        private System.Windows.Forms.Panel pnlReports;
        private System.Windows.Forms.Panel pnlReportsTop;
        private System.Windows.Forms.Label lblReportsTitle;
        private System.Windows.Forms.Button btnPrintReport;
        private System.Windows.Forms.Panel pnlReportsGrid;
        private System.Windows.Forms.Panel pnlChartsRow;
        private System.Windows.Forms.Panel pnlBarChartContainer;
        private System.Windows.Forms.Label lblBarChartTitle;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartSalesPerProduct;
        private System.Windows.Forms.Panel pnlPieChartContainer;
        private System.Windows.Forms.Label lblPieChartTitle;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartExpenseBreakdown;
        private System.Windows.Forms.Panel pnlCustomerSummary;
        private System.Windows.Forms.Label lblCustomerTitle;
        private System.Windows.Forms.DataGridView dgvCustomerSummary;
        private System.Windows.Forms.Panel pnlExpenses;
        private System.Windows.Forms.Panel pnlExpensesTop;
        private System.Windows.Forms.Button btnAddExpenseOpen;
        private System.Windows.Forms.Label lblExpenseCount;
        private System.Windows.Forms.Panel pnlExpensesGrid;
        private System.Windows.Forms.DataGridView dgvExpenseList;
        private System.Windows.Forms.Panel pnlAddExpense;
        private System.Windows.Forms.Label lblAddExpenseTitle;
        private System.Windows.Forms.Label lblExpCycle;
        private System.Windows.Forms.ComboBox cmbExpenseCycle;
        private System.Windows.Forms.Label lblExpType;
        private System.Windows.Forms.ComboBox cmbExpenseType;
        private System.Windows.Forms.Label lblExpDate;
        private System.Windows.Forms.DateTimePicker dtpExpenseDate;
        private System.Windows.Forms.Label lblExpAmount;
        private System.Windows.Forms.TextBox txtExpenseAmount;
        private System.Windows.Forms.Label lblExpNotes;
        private System.Windows.Forms.TextBox txtExpenseNotes;
        private System.Windows.Forms.Button btnSaveExpense;
        private System.Windows.Forms.Button btnCancelExpense;
        private System.Windows.Forms.Panel pnlActivityLog;
        private System.Windows.Forms.Label lblActivityLogTitle;
        private System.Windows.Forms.Label lblActivityLogCount;
        private System.Windows.Forms.DataGridView dgvActivityLog;
        private System.Windows.Forms.Panel pnlAccountManagement;
        private System.Windows.Forms.Label lblAccountMgmtTitle;
        private System.Windows.Forms.Label lblAccountCount;
        private System.Windows.Forms.Button btnAddAccount;
        private System.Windows.Forms.DataGridView dgvAccounts;
        private System.Windows.Forms.Panel pnlAddAccount;
        private System.Windows.Forms.Label lblAddAccountTitle;
        private System.Windows.Forms.Label lblAccUsername;
        private System.Windows.Forms.TextBox txtAccUsername;
        private System.Windows.Forms.Label lblAccFullName;
        private System.Windows.Forms.TextBox txtAccFullName;
        private System.Windows.Forms.Label lblAccPassword;
        private System.Windows.Forms.TextBox txtAccPassword;
        private System.Windows.Forms.Label lblAccRole;
        private System.Windows.Forms.ComboBox cmbAccRole;
        private System.Windows.Forms.Button btnSaveAccount;
        private System.Windows.Forms.Button btnCancelAccount;
        private System.Windows.Forms.Timer clockTimer;
    }
}