namespace RiceMillManagement
{
	partial class OwnerForm
	{

		private System.ComponentModel.IContainer components = null;


		protected override void Dispose(bool disposing)
		{
			if (disposing && (components != null))
			{
				components.Dispose();
			}

			base.Dispose(disposing);
		}

		#region Windows Form Designer generated code

		private void InitializeComponent()
		{
			this.components = new System.ComponentModel.Container();
			this.panelSidebar = new System.Windows.Forms.Panel();
			this.btnLogout = new System.Windows.Forms.Button();
			this.btnExpenses = new System.Windows.Forms.Button();
			this.btnReports = new System.Windows.Forms.Button();
			this.btnDashboard = new System.Windows.Forms.Button();
			this.panelLogo = new System.Windows.Forms.Panel();
			this.lblOwnerPanel = new System.Windows.Forms.Label();
			this.lblSystemName = new System.Windows.Forms.Label();
			this.panelHeader = new System.Windows.Forms.Panel();
			this.lblDateTime = new System.Windows.Forms.Label();
			this.lblHeaderSubtitle = new System.Windows.Forms.Label();
			this.lblHeaderTitle = new System.Windows.Forms.Label();
			this.panelMain = new System.Windows.Forms.Panel();
			this.panelDashboard = new System.Windows.Forms.Panel();
			this.grpDashboardNotes = new System.Windows.Forms.GroupBox();
			this.lblDashboardInfo = new System.Windows.Forms.Label();
			this.panelCardCycles = new System.Windows.Forms.Panel();
			this.lblTrackedCyclesTitle = new System.Windows.Forms.Label();
			this.lblTrackedCyclesValue = new System.Windows.Forms.Label();
			this.panelCardProfit = new System.Windows.Forms.Panel();
			this.lblNetProfitTitle = new System.Windows.Forms.Label();
			this.lblNetProfitValue = new System.Windows.Forms.Label();
			this.panelCardExpenses = new System.Windows.Forms.Panel();
			this.lblTotalExpensesTitle = new System.Windows.Forms.Label();
			this.lblTotalExpensesValue = new System.Windows.Forms.Label();
			this.panelCardSales = new System.Windows.Forms.Panel();
			this.lblTotalSalesTitle = new System.Windows.Forms.Label();
			this.lblTotalSalesValue = new System.Windows.Forms.Label();
			this.panelReports = new System.Windows.Forms.Panel();
			this.grpCustomerSummary = new System.Windows.Forms.GroupBox();
			this.dgvCustomerSummary = new System.Windows.Forms.DataGridView();
			this.grpSalesSummary = new System.Windows.Forms.GroupBox();
			this.dgvSalesSummary = new System.Windows.Forms.DataGridView();
			this.grpProfitReport = new System.Windows.Forms.GroupBox();
			this.dgvProfitReport = new System.Windows.Forms.DataGridView();
			this.panelExpenses = new System.Windows.Forms.Panel();
			this.grpExpenseList = new System.Windows.Forms.GroupBox();
			this.dgvExpenses = new System.Windows.Forms.DataGridView();
			this.grpExpenseEntry = new System.Windows.Forms.GroupBox();
			this.btnClearExpense = new System.Windows.Forms.Button();
			this.btnAddExpense = new System.Windows.Forms.Button();
			this.txtNotes = new System.Windows.Forms.TextBox();
			this.txtAmount = new System.Windows.Forms.TextBox();
			this.dtpExpenseDate = new System.Windows.Forms.DateTimePicker();
			this.cmbExpenseType = new System.Windows.Forms.ComboBox();
			this.cmbCycle = new System.Windows.Forms.ComboBox();
			this.lblNotes = new System.Windows.Forms.Label();
			this.lblAmount = new System.Windows.Forms.Label();
			this.lblExpenseDate = new System.Windows.Forms.Label();
			this.lblExpenseType = new System.Windows.Forms.Label();
			this.lblCycle = new System.Windows.Forms.Label();
			this.statusStrip1 = new System.Windows.Forms.StatusStrip();
			this.toolStripStatusLabel = new System.Windows.Forms.ToolStripStatusLabel();
			this.toolStripStatusTime = new System.Windows.Forms.ToolStripStatusLabel();
			this.timerClock = new System.Windows.Forms.Timer(this.components);
			this.panelSidebar.SuspendLayout();
			this.panelLogo.SuspendLayout();
			this.panelHeader.SuspendLayout();
			this.panelMain.SuspendLayout();
			this.panelDashboard.SuspendLayout();
			this.grpDashboardNotes.SuspendLayout();
			this.panelCardCycles.SuspendLayout();
			this.panelCardProfit.SuspendLayout();
			this.panelCardExpenses.SuspendLayout();
			this.panelCardSales.SuspendLayout();
			this.panelReports.SuspendLayout();
			this.grpCustomerSummary.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)(this.dgvCustomerSummary)).BeginInit();
			this.grpSalesSummary.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)(this.dgvSalesSummary)).BeginInit();
			this.grpProfitReport.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)(this.dgvProfitReport)).BeginInit();
			this.panelExpenses.SuspendLayout();
			this.grpExpenseList.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)(this.dgvExpenses)).BeginInit();
			this.grpExpenseEntry.SuspendLayout();
			this.statusStrip1.SuspendLayout();
			this.SuspendLayout();
			// 
			// panelSidebar
			// 
			this.panelSidebar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(28)))), ((int)(((byte)(40)))));
			this.panelSidebar.Controls.Add(this.btnLogout);
			this.panelSidebar.Controls.Add(this.btnExpenses);
			this.panelSidebar.Controls.Add(this.btnReports);
			this.panelSidebar.Controls.Add(this.btnDashboard);
			this.panelSidebar.Controls.Add(this.panelLogo);
			this.panelSidebar.Dock = System.Windows.Forms.DockStyle.Left;
			this.panelSidebar.Location = new System.Drawing.Point(0, 0);
			this.panelSidebar.Name = "panelSidebar";
			this.panelSidebar.Size = new System.Drawing.Size(250, 740);
			this.panelSidebar.TabIndex = 0;
			// 
			// btnLogout
			// 
			this.btnLogout.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(48)))), ((int)(((byte)(49)))));
			this.btnLogout.Cursor = System.Windows.Forms.Cursors.Hand;
			this.btnLogout.FlatAppearance.BorderSize = 0;
			this.btnLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.btnLogout.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
			this.btnLogout.ForeColor = System.Drawing.Color.White;
			this.btnLogout.Location = new System.Drawing.Point(20, 670);
			this.btnLogout.Name = "btnLogout";
			this.btnLogout.Size = new System.Drawing.Size(210, 42);
			this.btnLogout.TabIndex = 4;
			this.btnLogout.Text = "Logout";
			this.btnLogout.UseVisualStyleBackColor = false;
			// 
			// btnExpenses
			// 
			this.btnExpenses.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(44)))), ((int)(((byte)(62)))));
			this.btnExpenses.Cursor = System.Windows.Forms.Cursors.Hand;
			this.btnExpenses.FlatAppearance.BorderSize = 0;
			this.btnExpenses.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.btnExpenses.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
			this.btnExpenses.ForeColor = System.Drawing.Color.White;
			this.btnExpenses.Location = new System.Drawing.Point(20, 240);
			this.btnExpenses.Name = "btnExpenses";
			this.btnExpenses.Size = new System.Drawing.Size(210, 48);
			this.btnExpenses.TabIndex = 3;
			this.btnExpenses.Text = "Expenses";
			this.btnExpenses.UseVisualStyleBackColor = false;
			// 
			// btnReports
			// 
			this.btnReports.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(44)))), ((int)(((byte)(62)))));
			this.btnReports.Cursor = System.Windows.Forms.Cursors.Hand;
			this.btnReports.FlatAppearance.BorderSize = 0;
			this.btnReports.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.btnReports.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
			this.btnReports.ForeColor = System.Drawing.Color.White;
			this.btnReports.Location = new System.Drawing.Point(20, 180);
			this.btnReports.Name = "btnReports";
			this.btnReports.Size = new System.Drawing.Size(210, 48);
			this.btnReports.TabIndex = 2;
			this.btnReports.Text = "Reports";
			this.btnReports.UseVisualStyleBackColor = false;
			// 
			// btnDashboard
			// 
			this.btnDashboard.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(193)))), ((int)(((byte)(7)))));
			this.btnDashboard.Cursor = System.Windows.Forms.Cursors.Hand;
			this.btnDashboard.FlatAppearance.BorderSize = 0;
			this.btnDashboard.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.btnDashboard.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
			this.btnDashboard.ForeColor = System.Drawing.Color.White;
			this.btnDashboard.Location = new System.Drawing.Point(20, 120);
			this.btnDashboard.Name = "btnDashboard";
			this.btnDashboard.Size = new System.Drawing.Size(210, 48);
			this.btnDashboard.TabIndex = 1;
			this.btnDashboard.Text = "Dashboard";
			this.btnDashboard.UseVisualStyleBackColor = false;
			// 
			// panelLogo
			// 
			this.panelLogo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(22)))), ((int)(((byte)(35)))));
			this.panelLogo.Controls.Add(this.lblOwnerPanel);
			this.panelLogo.Controls.Add(this.lblSystemName);
			this.panelLogo.Dock = System.Windows.Forms.DockStyle.Top;
			this.panelLogo.Location = new System.Drawing.Point(0, 0);
			this.panelLogo.Name = "panelLogo";
			this.panelLogo.Size = new System.Drawing.Size(250, 100);
			this.panelLogo.TabIndex = 0;
			// 
			// lblOwnerPanel
			// 
			this.lblOwnerPanel.AutoSize = true;
			this.lblOwnerPanel.Font = new System.Drawing.Font("Segoe UI", 10F);
			this.lblOwnerPanel.ForeColor = System.Drawing.Color.Gainsboro;
			this.lblOwnerPanel.Location = new System.Drawing.Point(21, 58);
			this.lblOwnerPanel.Name = "lblOwnerPanel";
			this.lblOwnerPanel.Size = new System.Drawing.Size(87, 19);
			this.lblOwnerPanel.TabIndex = 1;
			this.lblOwnerPanel.Text = "Owner Panel";
			// 
			// lblSystemName
			// 
			this.lblSystemName.AutoSize = true;
			this.lblSystemName.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
			this.lblSystemName.ForeColor = System.Drawing.Color.White;
			this.lblSystemName.Location = new System.Drawing.Point(20, 22);
			this.lblSystemName.Name = "lblSystemName";
			this.lblSystemName.Size = new System.Drawing.Size(160, 21);
			this.lblSystemName.TabIndex = 0;
			this.lblSystemName.Text = "Rice Milling System";
			// 
			// panelHeader
			// 
			this.panelHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(35)))), ((int)(((byte)(50)))));
			this.panelHeader.Controls.Add(this.lblDateTime);
			this.panelHeader.Controls.Add(this.lblHeaderSubtitle);
			this.panelHeader.Controls.Add(this.lblHeaderTitle);
			this.panelHeader.Dock = System.Windows.Forms.DockStyle.Top;
			this.panelHeader.Location = new System.Drawing.Point(250, 0);
			this.panelHeader.Name = "panelHeader";
			this.panelHeader.Size = new System.Drawing.Size(1050, 100);
			this.panelHeader.TabIndex = 1;
			// 
			// lblDateTime
			// 
			this.lblDateTime.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
			this.lblDateTime.Font = new System.Drawing.Font("Segoe UI", 9.5F);
			this.lblDateTime.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(200)))), ((int)(((byte)(200)))));
			this.lblDateTime.Location = new System.Drawing.Point(628, 20);
			this.lblDateTime.Name = "lblDateTime";
			this.lblDateTime.Size = new System.Drawing.Size(390, 24);
			this.lblDateTime.TabIndex = 2;
			this.lblDateTime.Text = "Date and time";
			this.lblDateTime.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			// 
			// lblHeaderSubtitle
			// 
			this.lblHeaderSubtitle.AutoSize = true;
			this.lblHeaderSubtitle.Font = new System.Drawing.Font("Segoe UI", 10F);
			this.lblHeaderSubtitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(160)))), ((int)(((byte)(160)))), ((int)(((byte)(160)))));
			this.lblHeaderSubtitle.Location = new System.Drawing.Point(32, 60);
			this.lblHeaderSubtitle.Name = "lblHeaderSubtitle";
			this.lblHeaderSubtitle.Size = new System.Drawing.Size(219, 19);
			this.lblHeaderSubtitle.TabIndex = 1;
			this.lblHeaderSubtitle.Text = "Overview of business performance";
			// 
			// lblHeaderTitle
			// 
			this.lblHeaderTitle.AutoSize = true;
			this.lblHeaderTitle.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
			this.lblHeaderTitle.ForeColor = System.Drawing.Color.White;
			this.lblHeaderTitle.Location = new System.Drawing.Point(28, 15);
			this.lblHeaderTitle.Name = "lblHeaderTitle";
			this.lblHeaderTitle.Size = new System.Drawing.Size(220, 32);
			this.lblHeaderTitle.TabIndex = 0;
			this.lblHeaderTitle.Text = "Owner Dashboard";
			// 
			// panelMain
			// 
			this.panelMain.Controls.Add(this.panelDashboard);
			this.panelMain.Controls.Add(this.panelReports);
			this.panelMain.Controls.Add(this.panelExpenses);
			this.panelMain.Dock = System.Windows.Forms.DockStyle.Fill;
			this.panelMain.Location = new System.Drawing.Point(250, 100);
			this.panelMain.Name = "panelMain";
			this.panelMain.Size = new System.Drawing.Size(1050, 618);
			this.panelMain.TabIndex = 2;
			// 
			// panelDashboard
			// 
			this.panelDashboard.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(35)))), ((int)(((byte)(50)))));
			this.panelDashboard.Controls.Add(this.grpDashboardNotes);
			this.panelDashboard.Controls.Add(this.panelCardCycles);
			this.panelDashboard.Controls.Add(this.panelCardProfit);
			this.panelDashboard.Controls.Add(this.panelCardExpenses);
			this.panelDashboard.Controls.Add(this.panelCardSales);
			this.panelDashboard.Dock = System.Windows.Forms.DockStyle.Fill;
			this.panelDashboard.Location = new System.Drawing.Point(0, 0);
			this.panelDashboard.Name = "panelDashboard";
			this.panelDashboard.Padding = new System.Windows.Forms.Padding(20);
			this.panelDashboard.Size = new System.Drawing.Size(1050, 618);
			this.panelDashboard.TabIndex = 0;
			// 
			// grpDashboardNotes
			// 
			this.grpDashboardNotes.Controls.Add(this.lblDashboardInfo);
			this.grpDashboardNotes.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
			this.grpDashboardNotes.ForeColor = System.Drawing.Color.White;
			this.grpDashboardNotes.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(60)))), ((int)(((byte)(80)))));
			this.grpDashboardNotes.Location = new System.Drawing.Point(25, 212);
			this.grpDashboardNotes.Name = "grpDashboardNotes";
			this.grpDashboardNotes.Size = new System.Drawing.Size(980, 360);
			this.grpDashboardNotes.TabIndex = 4;
			this.grpDashboardNotes.TabStop = false;
			this.grpDashboardNotes.Text = "Business Overview";
			// 
			// lblDashboardInfo
			// 
			this.lblDashboardInfo.Font = new System.Drawing.Font("Segoe UI", 10F);
			this.lblDashboardInfo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(200)))), ((int)(((byte)(200)))));
			this.lblDashboardInfo.Location = new System.Drawing.Point(24, 38);
			this.lblDashboardInfo.Name = "lblDashboardInfo";
			this.lblDashboardInfo.Size = new System.Drawing.Size(930, 290);
			this.lblDashboardInfo.TabIndex = 0;
			this.lblDashboardInfo.Text = "Dashboard information";
			// 
			// panelCardCycles
			// 
			this.panelCardCycles.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(60)))), ((int)(((byte)(80)))));
			this.panelCardCycles.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.panelCardCycles.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(150)))), ((int)(((byte)(150)))), ((int)(((byte)(150)))));
			this.panelCardCycles.Controls.Add(this.lblTrackedCyclesTitle);
			this.panelCardCycles.Controls.Add(this.lblTrackedCyclesValue);
			this.panelCardCycles.Location = new System.Drawing.Point(790, 25);
			this.panelCardCycles.Name = "panelCardCycles";
			this.panelCardCycles.Size = new System.Drawing.Size(215, 160);
			this.panelCardCycles.TabIndex = 3;
			// 
			// lblTrackedCyclesTitle
			// 
			this.lblTrackedCyclesTitle.AutoSize = true;
			this.lblTrackedCyclesTitle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
			this.lblTrackedCyclesTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(160)))), ((int)(((byte)(160)))), ((int)(((byte)(160)))));
			this.lblTrackedCyclesTitle.Location = new System.Drawing.Point(18, 20);
			this.lblTrackedCyclesTitle.Name = "lblTrackedCyclesTitle";
			this.lblTrackedCyclesTitle.Size = new System.Drawing.Size(108, 19);
			this.lblTrackedCyclesTitle.TabIndex = 0;
			this.lblTrackedCyclesTitle.Text = "Tracked Cycles";
			// 
			// lblTrackedCyclesValue
			// 
			this.lblTrackedCyclesValue.AutoSize = true;
			this.lblTrackedCyclesValue.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
			this.lblTrackedCyclesValue.ForeColor = System.Drawing.Color.White;
			this.lblTrackedCyclesValue.Location = new System.Drawing.Point(18, 64);
			this.lblTrackedCyclesValue.Name = "lblTrackedCyclesValue";
			this.lblTrackedCyclesValue.Size = new System.Drawing.Size(33, 37);
			this.lblTrackedCyclesValue.TabIndex = 1;
			this.lblTrackedCyclesValue.Text = "0";
			// 
			// panelCardProfit
			// 
			this.panelCardProfit.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(60)))), ((int)(((byte)(80)))));
			this.panelCardProfit.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.panelCardProfit.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(150)))), ((int)(((byte)(150)))), ((int)(((byte)(150)))));
			this.panelCardProfit.Controls.Add(this.lblNetProfitTitle);
			this.panelCardProfit.Controls.Add(this.lblNetProfitValue);
			this.panelCardProfit.Location = new System.Drawing.Point(535, 25);
			this.panelCardProfit.Name = "panelCardProfit";
			this.panelCardProfit.Size = new System.Drawing.Size(215, 160);
			this.panelCardProfit.TabIndex = 2;
			// 
			// lblNetProfitTitle
			// 
			this.lblNetProfitTitle.AutoSize = true;
			this.lblNetProfitTitle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
			this.lblNetProfitTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(160)))), ((int)(((byte)(160)))), ((int)(((byte)(160)))));
			this.lblNetProfitTitle.Location = new System.Drawing.Point(18, 20);
			this.lblNetProfitTitle.Name = "lblNetProfitTitle";
			this.lblNetProfitTitle.Size = new System.Drawing.Size(75, 19);
			this.lblNetProfitTitle.TabIndex = 0;
			this.lblNetProfitTitle.Text = "Net Profit";
			// 
			// lblNetProfitValue
			// 
			this.lblNetProfitValue.AutoSize = true;
			this.lblNetProfitValue.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
			this.lblNetProfitValue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(193)))), ((int)(((byte)(7)))));
			this.lblNetProfitValue.Location = new System.Drawing.Point(18, 64);
			this.lblNetProfitValue.Name = "lblNetProfitValue";
			this.lblNetProfitValue.Size = new System.Drawing.Size(89, 37);
			this.lblNetProfitValue.TabIndex = 1;
			this.lblNetProfitValue.Text = "₱0.00";
			// 
			// panelCardExpenses
			// 
			this.panelCardExpenses.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(60)))), ((int)(((byte)(80)))));
			this.panelCardExpenses.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.panelCardExpenses.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(150)))), ((int)(((byte)(150)))), ((int)(((byte)(150)))));
			this.panelCardExpenses.Controls.Add(this.lblTotalExpensesTitle);
			this.panelCardExpenses.Controls.Add(this.lblTotalExpensesValue);
			this.panelCardExpenses.Location = new System.Drawing.Point(280, 25);
			this.panelCardExpenses.Name = "panelCardExpenses";
			this.panelCardExpenses.Size = new System.Drawing.Size(215, 160);
			this.panelCardExpenses.TabIndex = 1;
			// 
			// lblTotalExpensesTitle
			// 
			this.lblTotalExpensesTitle.AutoSize = true;
			this.lblTotalExpensesTitle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
			this.lblTotalExpensesTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(160)))), ((int)(((byte)(160)))), ((int)(((byte)(160)))));
			this.lblTotalExpensesTitle.Location = new System.Drawing.Point(18, 20);
			this.lblTotalExpensesTitle.Name = "lblTotalExpensesTitle";
			this.lblTotalExpensesTitle.Size = new System.Drawing.Size(106, 19);
			this.lblTotalExpensesTitle.TabIndex = 0;
			this.lblTotalExpensesTitle.Text = "Total Expenses";
			// 
			// lblTotalExpensesValue
			// 
			this.lblTotalExpensesValue.AutoSize = true;
			this.lblTotalExpensesValue.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
			this.lblTotalExpensesValue.ForeColor = System.Drawing.Color.White;
			this.lblTotalExpensesValue.Location = new System.Drawing.Point(18, 64);
			this.lblTotalExpensesValue.Name = "lblTotalExpensesValue";
			this.lblTotalExpensesValue.Size = new System.Drawing.Size(89, 37);
			this.lblTotalExpensesValue.TabIndex = 1;
			this.lblTotalExpensesValue.Text = "₱0.00";
			// 
			// panelCardSales
			// 
			this.panelCardSales.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(60)))), ((int)(((byte)(80)))));
			this.panelCardSales.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.panelCardSales.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(150)))), ((int)(((byte)(150)))), ((int)(((byte)(150)))));
			this.panelCardSales.Controls.Add(this.lblTotalSalesTitle);
			this.panelCardSales.Controls.Add(this.lblTotalSalesValue);
			this.panelCardSales.Location = new System.Drawing.Point(25, 25);
			this.panelCardSales.Name = "panelCardSales";
			this.panelCardSales.Size = new System.Drawing.Size(215, 160);
			this.panelCardSales.TabIndex = 0;
			// 
			// lblTotalSalesTitle
			// 
			this.lblTotalSalesTitle.AutoSize = true;
			this.lblTotalSalesTitle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
			this.lblTotalSalesTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(160)))), ((int)(((byte)(160)))), ((int)(((byte)(160)))));
			this.lblTotalSalesTitle.Location = new System.Drawing.Point(18, 20);
			this.lblTotalSalesTitle.Name = "lblTotalSalesTitle";
			this.lblTotalSalesTitle.Size = new System.Drawing.Size(80, 19);
			this.lblTotalSalesTitle.TabIndex = 0;
			this.lblTotalSalesTitle.Text = "Total Sales";
			// 
			// lblTotalSalesValue
			// 
			this.lblTotalSalesValue.AutoSize = true;
			this.lblTotalSalesValue.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
			this.lblTotalSalesValue.ForeColor = System.Drawing.Color.White;
			this.lblTotalSalesValue.Location = new System.Drawing.Point(18, 64);
			this.lblTotalSalesValue.Name = "lblTotalSalesValue";
			this.lblTotalSalesValue.Size = new System.Drawing.Size(89, 37);
			this.lblTotalSalesValue.TabIndex = 1;
			this.lblTotalSalesValue.Text = "₱0.00";
			// 
			// panelReports
			// 
			this.panelReports.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(35)))), ((int)(((byte)(50)))));
			this.panelReports.Controls.Add(this.grpCustomerSummary);
			this.panelReports.Controls.Add(this.grpSalesSummary);
			this.panelReports.Controls.Add(this.grpProfitReport);
			this.panelReports.Dock = System.Windows.Forms.DockStyle.Fill;
			this.panelReports.Location = new System.Drawing.Point(0, 0);
			this.panelReports.Name = "panelReports";
			this.panelReports.Padding = new System.Windows.Forms.Padding(20);
			this.panelReports.Size = new System.Drawing.Size(1050, 618);
			this.panelReports.TabIndex = 1;
			this.panelReports.Visible = false;
			// 
			// grpCustomerSummary
			// 
			this.grpCustomerSummary.Controls.Add(this.dgvCustomerSummary);
			this.grpCustomerSummary.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
			this.grpCustomerSummary.ForeColor = System.Drawing.Color.White;
			this.grpCustomerSummary.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(60)))), ((int)(((byte)(80)))));
			this.grpCustomerSummary.Location = new System.Drawing.Point(25, 360);
			this.grpCustomerSummary.Name = "grpCustomerSummary";
			this.grpCustomerSummary.Size = new System.Drawing.Size(980, 220);
			this.grpCustomerSummary.TabIndex = 2;
			this.grpCustomerSummary.TabStop = false;
			this.grpCustomerSummary.Text = "Customer Summary";
			// 
			// dgvCustomerSummary
			// 
			this.dgvCustomerSummary.AllowUserToAddRows = false;
			this.dgvCustomerSummary.AllowUserToDeleteRows = false;
			this.dgvCustomerSummary.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
			this.dgvCustomerSummary.BackgroundColor = System.Drawing.Color.White;
			this.dgvCustomerSummary.BorderStyle = System.Windows.Forms.BorderStyle.None;
			this.dgvCustomerSummary.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			this.dgvCustomerSummary.Dock = System.Windows.Forms.DockStyle.Fill;
			this.dgvCustomerSummary.Location = new System.Drawing.Point(3, 23);
			this.dgvCustomerSummary.Name = "dgvCustomerSummary";
			this.dgvCustomerSummary.ReadOnly = true;
			this.dgvCustomerSummary.RowHeadersVisible = false;
			this.dgvCustomerSummary.RowHeadersWidth = 51;
			this.dgvCustomerSummary.RowTemplate.Height = 29;
			this.dgvCustomerSummary.Size = new System.Drawing.Size(974, 194);
			this.dgvCustomerSummary.TabIndex = 0;
			// 
			// grpSalesSummary
			// 
			this.grpSalesSummary.Controls.Add(this.dgvSalesSummary);
			this.grpSalesSummary.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
			this.grpSalesSummary.ForeColor = System.Drawing.Color.White;
			this.grpSalesSummary.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(60)))), ((int)(((byte)(80)))));
			this.grpSalesSummary.Location = new System.Drawing.Point(535, 25);
			this.grpSalesSummary.Name = "grpSalesSummary";
			this.grpSalesSummary.Size = new System.Drawing.Size(470, 300);
			this.grpSalesSummary.TabIndex = 1;
			this.grpSalesSummary.TabStop = false;
			this.grpSalesSummary.Text = "Sales Summary";
			// 
			// dgvSalesSummary
			// 
			this.dgvSalesSummary.AllowUserToAddRows = false;
			this.dgvSalesSummary.AllowUserToDeleteRows = false;
			this.dgvSalesSummary.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
			this.dgvSalesSummary.BackgroundColor = System.Drawing.Color.White;
			this.dgvSalesSummary.BorderStyle = System.Windows.Forms.BorderStyle.None;
			this.dgvSalesSummary.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			this.dgvSalesSummary.Dock = System.Windows.Forms.DockStyle.Fill;
			this.dgvSalesSummary.Location = new System.Drawing.Point(3, 23);
			this.dgvSalesSummary.Name = "dgvSalesSummary";
			this.dgvSalesSummary.ReadOnly = true;
			this.dgvSalesSummary.RowHeadersVisible = false;
			this.dgvSalesSummary.RowHeadersWidth = 51;
			this.dgvSalesSummary.RowTemplate.Height = 29;
			this.dgvSalesSummary.Size = new System.Drawing.Size(464, 274);
			this.dgvSalesSummary.TabIndex = 0;
			// 
			// grpProfitReport
			// 
			this.grpProfitReport.Controls.Add(this.dgvProfitReport);
			this.grpProfitReport.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
			this.grpProfitReport.ForeColor = System.Drawing.Color.White;
			this.grpProfitReport.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(60)))), ((int)(((byte)(80)))));
			this.grpProfitReport.Location = new System.Drawing.Point(25, 25);
			this.grpProfitReport.Name = "grpProfitReport";
			this.grpProfitReport.Size = new System.Drawing.Size(470, 300);
			this.grpProfitReport.TabIndex = 0;
			this.grpProfitReport.TabStop = false;
			this.grpProfitReport.Text = "Profit Report";
			// 
			// dgvProfitReport
			// 
			this.dgvProfitReport.AllowUserToAddRows = false;
			this.dgvProfitReport.AllowUserToDeleteRows = false;
			this.dgvProfitReport.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
			this.dgvProfitReport.BackgroundColor = System.Drawing.Color.White;
			this.dgvProfitReport.BorderStyle = System.Windows.Forms.BorderStyle.None;
			this.dgvProfitReport.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			this.dgvProfitReport.Dock = System.Windows.Forms.DockStyle.Fill;
			this.dgvProfitReport.Location = new System.Drawing.Point(3, 23);
			this.dgvProfitReport.Name = "dgvProfitReport";
			this.dgvProfitReport.ReadOnly = true;
			this.dgvProfitReport.RowHeadersVisible = false;
			this.dgvProfitReport.RowHeadersWidth = 51;
			this.dgvProfitReport.RowTemplate.Height = 29;
			this.dgvProfitReport.Size = new System.Drawing.Size(464, 274);
			this.dgvProfitReport.TabIndex = 0;
			// 
			// panelExpenses
			// 
			this.panelExpenses.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(35)))), ((int)(((byte)(50)))));
			this.panelExpenses.Controls.Add(this.grpExpenseList);
			this.panelExpenses.Controls.Add(this.grpExpenseEntry);
			this.panelExpenses.Dock = System.Windows.Forms.DockStyle.Fill;
			this.panelExpenses.Location = new System.Drawing.Point(0, 0);
			this.panelExpenses.Name = "panelExpenses";
			this.panelExpenses.Padding = new System.Windows.Forms.Padding(20);
			this.panelExpenses.Size = new System.Drawing.Size(1050, 618);
			this.panelExpenses.TabIndex = 2;
			this.panelExpenses.Visible = false;
			// 
			// grpExpenseList
			// 
			this.grpExpenseList.Controls.Add(this.dgvExpenses);
			this.grpExpenseList.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
			this.grpExpenseList.ForeColor = System.Drawing.Color.White;
			this.grpExpenseList.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(60)))), ((int)(((byte)(80)))));
			this.grpExpenseList.Location = new System.Drawing.Point(25, 250);
			this.grpExpenseList.Name = "grpExpenseList";
			this.grpExpenseList.Size = new System.Drawing.Size(980, 330);
			this.grpExpenseList.TabIndex = 1;
			this.grpExpenseList.TabStop = false;
			this.grpExpenseList.Text = "Expense Records";
			// 
			// dgvExpenses
			// 
			this.dgvExpenses.AllowUserToAddRows = false;
			this.dgvExpenses.AllowUserToDeleteRows = false;
			this.dgvExpenses.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
			this.dgvExpenses.BackgroundColor = System.Drawing.Color.White;
			this.dgvExpenses.BorderStyle = System.Windows.Forms.BorderStyle.None;
			this.dgvExpenses.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			this.dgvExpenses.Dock = System.Windows.Forms.DockStyle.Fill;
			this.dgvExpenses.Location = new System.Drawing.Point(3, 23);
			this.dgvExpenses.Name = "dgvExpenses";
			this.dgvExpenses.ReadOnly = true;
			this.dgvExpenses.RowHeadersVisible = false;
			this.dgvExpenses.RowHeadersWidth = 51;
			this.dgvExpenses.RowTemplate.Height = 29;
			this.dgvExpenses.Size = new System.Drawing.Size(974, 304);
			this.dgvExpenses.TabIndex = 0;
			// 
			// grpExpenseEntry
			// 
			this.grpExpenseEntry.Controls.Add(this.btnClearExpense);
			this.grpExpenseEntry.Controls.Add(this.btnAddExpense);
			this.grpExpenseEntry.Controls.Add(this.txtNotes);
			this.grpExpenseEntry.Controls.Add(this.txtAmount);
			this.grpExpenseEntry.Controls.Add(this.dtpExpenseDate);
			this.grpExpenseEntry.Controls.Add(this.cmbExpenseType);
			this.grpExpenseEntry.Controls.Add(this.cmbCycle);
			this.grpExpenseEntry.Controls.Add(this.lblNotes);
			this.grpExpenseEntry.Controls.Add(this.lblAmount);
			this.grpExpenseEntry.Controls.Add(this.lblExpenseDate);
			this.grpExpenseEntry.Controls.Add(this.lblExpenseType);
			this.grpExpenseEntry.Controls.Add(this.lblCycle);
			this.grpExpenseEntry.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
			this.grpExpenseEntry.ForeColor = System.Drawing.Color.White;
			this.grpExpenseEntry.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(60)))), ((int)(((byte)(80)))));
			this.grpExpenseEntry.Location = new System.Drawing.Point(25, 25);
			this.grpExpenseEntry.Name = "grpExpenseEntry";
			this.grpExpenseEntry.Size = new System.Drawing.Size(980, 200);
			this.grpExpenseEntry.TabIndex = 0;
			this.grpExpenseEntry.TabStop = false;
			this.grpExpenseEntry.Text = "Add Expense";
			// 
			// btnClearExpense
			// 
			this.btnClearExpense.BackColor = System.Drawing.Color.Gray;
			this.btnClearExpense.Cursor = System.Windows.Forms.Cursors.Hand;
			this.btnClearExpense.FlatAppearance.BorderSize = 0;
			this.btnClearExpense.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.btnClearExpense.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
			this.btnClearExpense.ForeColor = System.Drawing.Color.White;
			this.btnClearExpense.Location = new System.Drawing.Point(800, 132);
			this.btnClearExpense.Name = "btnClearExpense";
			this.btnClearExpense.Size = new System.Drawing.Size(150, 38);
			this.btnClearExpense.TabIndex = 11;
			this.btnClearExpense.Text = "Clear";
			this.btnClearExpense.UseVisualStyleBackColor = false;
			// 
			// btnAddExpense
			// 
			this.btnAddExpense.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(193)))), ((int)(((byte)(7)))));
			this.btnAddExpense.Cursor = System.Windows.Forms.Cursors.Hand;
			this.btnAddExpense.FlatAppearance.BorderSize = 0;
			this.btnAddExpense.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.btnAddExpense.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
			this.btnAddExpense.ForeColor = System.Drawing.Color.White;
			this.btnAddExpense.Location = new System.Drawing.Point(630, 132);
			this.btnAddExpense.Name = "btnAddExpense";
			this.btnAddExpense.Size = new System.Drawing.Size(150, 38);
			this.btnAddExpense.TabIndex = 10;
			this.btnAddExpense.Text = "Add Expense";
			this.btnAddExpense.UseVisualStyleBackColor = false;
			// 
			// txtNotes
			// 
			this.txtNotes.Font = new System.Drawing.Font("Segoe UI", 10F);
			this.txtNotes.Location = new System.Drawing.Point(25, 140);
			this.txtNotes.Name = "txtNotes";
			this.txtNotes.Size = new System.Drawing.Size(580, 25);
			this.txtNotes.TabIndex = 9;
			// 
			// txtAmount
			// 
			this.txtAmount.Font = new System.Drawing.Font("Segoe UI", 10F);
			this.txtAmount.Location = new System.Drawing.Point(750, 66);
			this.txtAmount.Name = "txtAmount";
			this.txtAmount.Size = new System.Drawing.Size(200, 25);
			this.txtAmount.TabIndex = 8;
			// 
			// dtpExpenseDate
			// 
			this.dtpExpenseDate.Font = new System.Drawing.Font("Segoe UI", 10F);
			this.dtpExpenseDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
			this.dtpExpenseDate.Location = new System.Drawing.Point(515, 66);
			this.dtpExpenseDate.Name = "dtpExpenseDate";
			this.dtpExpenseDate.Size = new System.Drawing.Size(200, 25);
			this.dtpExpenseDate.TabIndex = 7;
			// 
			// cmbExpenseType
			// 
			this.cmbExpenseType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cmbExpenseType.Font = new System.Drawing.Font("Segoe UI", 10F);
			this.cmbExpenseType.FormattingEnabled = true;
			this.cmbExpenseType.Location = new System.Drawing.Point(270, 66);
			this.cmbExpenseType.Name = "cmbExpenseType";
			this.cmbExpenseType.Size = new System.Drawing.Size(210, 25);
			this.cmbExpenseType.TabIndex = 6;
			// 
			// cmbCycle
			// 
			this.cmbCycle.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cmbCycle.Font = new System.Drawing.Font("Segoe UI", 10F);
			this.cmbCycle.FormattingEnabled = true;
			this.cmbCycle.Location = new System.Drawing.Point(25, 66);
			this.cmbCycle.Name = "cmbCycle";
			this.cmbCycle.Size = new System.Drawing.Size(210, 25);
			this.cmbCycle.TabIndex = 5;
			// 
			// lblNotes
			// 
			this.lblNotes.AutoSize = true;
			this.lblNotes.Font = new System.Drawing.Font("Segoe UI", 10F);
			this.lblNotes.ForeColor = System.Drawing.Color.White;
			this.lblNotes.Location = new System.Drawing.Point(25, 112);
			this.lblNotes.Name = "lblNotes";
			this.lblNotes.Size = new System.Drawing.Size(45, 19);
			this.lblNotes.TabIndex = 4;
			this.lblNotes.Text = "Notes";
			// 
			// lblAmount
			// 
			this.lblAmount.AutoSize = true;
			this.lblAmount.Font = new System.Drawing.Font("Segoe UI", 10F);
			this.lblAmount.ForeColor = System.Drawing.Color.White;
			this.lblAmount.Location = new System.Drawing.Point(750, 38);
			this.lblAmount.Name = "lblAmount";
			this.lblAmount.Size = new System.Drawing.Size(59, 19);
			this.lblAmount.TabIndex = 3;
			this.lblAmount.Text = "Amount";
			// 
			// lblExpenseDate
			// 
			this.lblExpenseDate.AutoSize = true;
			this.lblExpenseDate.Font = new System.Drawing.Font("Segoe UI", 10F);
			this.lblExpenseDate.ForeColor = System.Drawing.Color.White;
			this.lblExpenseDate.Location = new System.Drawing.Point(515, 38);
			this.lblExpenseDate.Name = "lblExpenseDate";
			this.lblExpenseDate.Size = new System.Drawing.Size(38, 19);
			this.lblExpenseDate.TabIndex = 2;
			this.lblExpenseDate.Text = "Date";
			// 
			// lblExpenseType
			// 
			this.lblExpenseType.AutoSize = true;
			this.lblExpenseType.Font = new System.Drawing.Font("Segoe UI", 10F);
			this.lblExpenseType.ForeColor = System.Drawing.Color.White;
			this.lblExpenseType.Location = new System.Drawing.Point(270, 38);
			this.lblExpenseType.Name = "lblExpenseType";
			this.lblExpenseType.Size = new System.Drawing.Size(90, 19);
			this.lblExpenseType.TabIndex = 1;
			this.lblExpenseType.Text = "Expense Type";
			// 
			// lblCycle
			// 
			this.lblCycle.AutoSize = true;
			this.lblCycle.Font = new System.Drawing.Font("Segoe UI", 10F);
			this.lblCycle.ForeColor = System.Drawing.Color.White;
			this.lblCycle.Location = new System.Drawing.Point(25, 38);
			this.lblCycle.Name = "lblCycle";
			this.lblCycle.Size = new System.Drawing.Size(86, 19);
			this.lblCycle.TabIndex = 0;
			this.lblCycle.Text = "Milling Cycle";
			// 
			// statusStrip1
			// 
			this.statusStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
			this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
			this.toolStripStatusLabel,
			this.toolStripStatusTime});
			this.statusStrip1.Location = new System.Drawing.Point(250, 718);
			this.statusStrip1.Name = "statusStrip1";
			this.statusStrip1.Size = new System.Drawing.Size(1050, 22);
			this.statusStrip1.TabIndex = 3;
			this.statusStrip1.Text = "statusStrip1";
			// 
			// toolStripStatusLabel
			// 
			this.toolStripStatusLabel.Name = "toolStripStatusLabel";
			this.toolStripStatusLabel.Size = new System.Drawing.Size(39, 17);
			this.toolStripStatusLabel.Text = "Ready";
			// 
			// toolStripStatusTime
			// 
			this.toolStripStatusTime.Name = "toolStripStatusTime";
			this.toolStripStatusTime.Size = new System.Drawing.Size(0, 17);
			// 
			// timerClock
			// 
			this.timerClock.Interval = 1000;
			// 
			// OwnerForm
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(1300, 740);
			this.Controls.Add(this.panelMain);
			this.Controls.Add(this.statusStrip1);
			this.Controls.Add(this.panelHeader);
			this.Controls.Add(this.panelSidebar);
			this.Font = new System.Drawing.Font("Segoe UI", 9F);
			this.MinimumSize = new System.Drawing.Size(1200, 740);
			this.Name = "OwnerForm";
			this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Rice Milling Management - Owner";
			this.panelSidebar.ResumeLayout(false);
			this.panelLogo.ResumeLayout(false);
			this.panelLogo.PerformLayout();
			this.panelHeader.ResumeLayout(false);
			this.panelHeader.PerformLayout();
			this.panelMain.ResumeLayout(false);
			this.panelDashboard.ResumeLayout(false);
			this.grpDashboardNotes.ResumeLayout(false);
			this.panelCardCycles.ResumeLayout(false);
			this.panelCardCycles.PerformLayout();
			this.panelCardProfit.ResumeLayout(false);
			this.panelCardProfit.PerformLayout();
			this.panelCardExpenses.ResumeLayout(false);
			this.panelCardExpenses.PerformLayout();
			this.panelCardSales.ResumeLayout(false);
			this.panelCardSales.PerformLayout();
			this.panelReports.ResumeLayout(false);
			this.grpCustomerSummary.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)(this.dgvCustomerSummary)).EndInit();
			this.grpSalesSummary.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)(this.dgvSalesSummary)).EndInit();
			this.grpProfitReport.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)(this.dgvProfitReport)).EndInit();
			this.panelExpenses.ResumeLayout(false);
			this.grpExpenseList.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)(this.dgvExpenses)).EndInit();
			this.grpExpenseEntry.ResumeLayout(false);
			this.grpExpenseEntry.PerformLayout();
			this.statusStrip1.ResumeLayout(false);
			this.statusStrip1.PerformLayout();
			this.ResumeLayout(false);
			this.PerformLayout();

		}

		#endregion

		private System.Windows.Forms.Panel panelSidebar;
		private System.Windows.Forms.Button btnLogout;
		private System.Windows.Forms.Button btnExpenses;
		private System.Windows.Forms.Button btnReports;
		private System.Windows.Forms.Button btnDashboard;
		private System.Windows.Forms.Panel panelLogo;
		private System.Windows.Forms.Label lblOwnerPanel;
		private System.Windows.Forms.Label lblSystemName;
		private System.Windows.Forms.Panel panelHeader;
		private System.Windows.Forms.Label lblDateTime;
		private System.Windows.Forms.Label lblHeaderSubtitle;
		private System.Windows.Forms.Label lblHeaderTitle;
		private System.Windows.Forms.Panel panelMain;
		private System.Windows.Forms.Panel panelDashboard;
		private System.Windows.Forms.Panel panelReports;
		private System.Windows.Forms.Panel panelExpenses;
		private System.Windows.Forms.Panel panelCardSales;
		private System.Windows.Forms.Label lblTotalSalesTitle;
		private System.Windows.Forms.Label lblTotalSalesValue;
		private System.Windows.Forms.Panel panelCardExpenses;
		private System.Windows.Forms.Label lblTotalExpensesTitle;
		private System.Windows.Forms.Label lblTotalExpensesValue;
		private System.Windows.Forms.Panel panelCardProfit;
		private System.Windows.Forms.Label lblNetProfitTitle;
		private System.Windows.Forms.Label lblNetProfitValue;
		private System.Windows.Forms.Panel panelCardCycles;
		private System.Windows.Forms.Label lblTrackedCyclesTitle;
		private System.Windows.Forms.Label lblTrackedCyclesValue;
		private System.Windows.Forms.GroupBox grpDashboardNotes;
		private System.Windows.Forms.Label lblDashboardInfo;
		private System.Windows.Forms.GroupBox grpProfitReport;
		private System.Windows.Forms.DataGridView dgvProfitReport;
		private System.Windows.Forms.GroupBox grpSalesSummary;
		private System.Windows.Forms.DataGridView dgvSalesSummary;
		private System.Windows.Forms.GroupBox grpCustomerSummary;
		private System.Windows.Forms.DataGridView dgvCustomerSummary;
		private System.Windows.Forms.GroupBox grpExpenseEntry;
		private System.Windows.Forms.Button btnClearExpense;
		private System.Windows.Forms.Button btnAddExpense;
		private System.Windows.Forms.TextBox txtNotes;
		private System.Windows.Forms.TextBox txtAmount;
		private System.Windows.Forms.DateTimePicker dtpExpenseDate;
		private System.Windows.Forms.ComboBox cmbExpenseType;
		private System.Windows.Forms.ComboBox cmbCycle;
		private System.Windows.Forms.Label lblNotes;
		private System.Windows.Forms.Label lblAmount;
		private System.Windows.Forms.Label lblExpenseDate;
		private System.Windows.Forms.Label lblExpenseType;
		private System.Windows.Forms.Label lblCycle;
		private System.Windows.Forms.GroupBox grpExpenseList;
		private System.Windows.Forms.DataGridView dgvExpenses;
		private System.Windows.Forms.StatusStrip statusStrip1;
		private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel;
		private System.Windows.Forms.ToolStripStatusLabel toolStripStatusTime;
		private System.Windows.Forms.Timer timerClock;
	}
}