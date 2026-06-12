namespace RiceFlow_Management_System
{
    partial class StaffForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(StaffForm));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            this.pnlSidebar = new System.Windows.Forms.Panel();
            this.pnlLogo = new System.Windows.Forms.Panel();
            this.picsideLogo = new System.Windows.Forms.PictureBox();
            this.lblBrandName = new System.Windows.Forms.Label();
            this.lblBrandTag = new System.Windows.Forms.Label();
            this.btnDashboard = new System.Windows.Forms.Button();
            this.btnMillingSchedule = new System.Windows.Forms.Button();
            this.btnInventory = new System.Windows.Forms.Button();
            this.pnlUserInfo = new System.Windows.Forms.Panel();
            this.lblUsername = new System.Windows.Forms.Label();
            this.lblRole = new System.Windows.Forms.Label();
            this.btnLogout = new System.Windows.Forms.Button();
            this.pnlTitleBar = new System.Windows.Forms.Panel();
            this.lblTitleBar = new System.Windows.Forms.Label();
            this.btnMinimize = new System.Windows.Forms.Button();
            this.btnMaximize = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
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
            this.pnlRecentMilling = new System.Windows.Forms.Panel();
            this.lblRecentMillingTitle = new System.Windows.Forms.Label();
            this.lblRecentMillingSub = new System.Windows.Forms.Label();
            this.dgvRecentMilling = new System.Windows.Forms.DataGridView();
            this.pnlMillingSchedule = new System.Windows.Forms.Panel();
            this.pnlMillingTop = new System.Windows.Forms.Panel();
            this.btnAddMilling = new System.Windows.Forms.Button();
            this.lblMillingCount = new System.Windows.Forms.Label();
            this.pnlMillingGrid = new System.Windows.Forms.Panel();
            this.dgvMillingSchedule = new System.Windows.Forms.DataGridView();
            this.pnlAddMilling = new System.Windows.Forms.Panel();
            this.lblAddMillingTitle = new System.Windows.Forms.Label();
            this.lblMCustName = new System.Windows.Forms.Label();
            this.txtMCustName = new System.Windows.Forms.TextBox();
            this.lblMAddress = new System.Windows.Forms.Label();
            this.txtMAddress = new System.Windows.Forms.TextBox();
            this.lblMContact = new System.Windows.Forms.Label();
            this.txtMContact = new System.Windows.Forms.TextBox();
            this.lblMDate = new System.Windows.Forms.Label();
            this.dtpMDate = new System.Windows.Forms.DateTimePicker();
            this.lblDeliveryDate = new System.Windows.Forms.Label();
            this.dtpDeliveryDate = new System.Windows.Forms.DateTimePicker();
            this.lblMType = new System.Windows.Forms.Label();
            this.cmbMType = new System.Windows.Forms.ComboBox();
            this.lblMQty = new System.Windows.Forms.Label();
            this.txtMQty = new System.Windows.Forms.TextBox();
            this.btnSaveMilling = new System.Windows.Forms.Button();
            this.btnCancelMilling = new System.Windows.Forms.Button();
            this.pnlInventory = new System.Windows.Forms.Panel();
            this.pnlInventoryTop = new System.Windows.Forms.Panel();
            this.btnAddProduct = new System.Windows.Forms.Button();
            this.btnRestock = new System.Windows.Forms.Button();
            this.lblInventoryCount = new System.Windows.Forms.Label();
            this.pnlInventoryGrid = new System.Windows.Forms.Panel();
            this.dgvInventory = new System.Windows.Forms.DataGridView();
            this.pnlAddProduct = new System.Windows.Forms.Panel();
            this.lblAddProductTitle = new System.Windows.Forms.Label();
            this.lblProdName = new System.Windows.Forms.Label();
            this.txtProductName = new System.Windows.Forms.TextBox();
            this.lblRiceType = new System.Windows.Forms.Label();
            this.cmbRiceType = new System.Windows.Forms.ComboBox();
            this.lblStock = new System.Windows.Forms.Label();
            this.txtStock = new System.Windows.Forms.TextBox();
            this.lblPrice = new System.Windows.Forms.Label();
            this.txtPrice = new System.Windows.Forms.TextBox();
            this.lblThreshold = new System.Windows.Forms.Label();
            this.txtThreshold = new System.Windows.Forms.TextBox();
            this.btnSaveProduct = new System.Windows.Forms.Button();
            this.btnCancelProduct = new System.Windows.Forms.Button();
            this.pnlRestock = new System.Windows.Forms.Panel();
            this.lblRestockTitle = new System.Windows.Forms.Label();
            this.lblRestockProduct = new System.Windows.Forms.Label();
            this.cmbRestockProduct = new System.Windows.Forms.ComboBox();
            this.lblRestockQty = new System.Windows.Forms.Label();
            this.txtRestockQty = new System.Windows.Forms.TextBox();
            this.btnSaveRestock = new System.Windows.Forms.Button();
            this.btnCancelRestock = new System.Windows.Forms.Button();
            this.clockTimer = new System.Windows.Forms.Timer(this.components);
            this.pnlSidebar.SuspendLayout();
            this.pnlLogo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picsideLogo)).BeginInit();
            this.pnlUserInfo.SuspendLayout();
            this.pnlTitleBar.SuspendLayout();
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
            this.pnlRecentMilling.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRecentMilling)).BeginInit();
            this.pnlMillingSchedule.SuspendLayout();
            this.pnlMillingTop.SuspendLayout();
            this.pnlMillingGrid.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMillingSchedule)).BeginInit();
            this.pnlAddMilling.SuspendLayout();
            this.pnlInventory.SuspendLayout();
            this.pnlInventoryTop.SuspendLayout();
            this.pnlInventoryGrid.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvInventory)).BeginInit();
            this.pnlAddProduct.SuspendLayout();
            this.pnlRestock.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlSidebar
            // 
            this.pnlSidebar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(29)))), ((int)(((byte)(39)))));
            this.pnlSidebar.Controls.Add(this.pnlLogo);
            this.pnlSidebar.Controls.Add(this.btnDashboard);
            this.pnlSidebar.Controls.Add(this.btnMillingSchedule);
            this.pnlSidebar.Controls.Add(this.btnInventory);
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
            // btnMillingSchedule
            // 
            this.btnMillingSchedule.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnMillingSchedule.FlatAppearance.BorderSize = 0;
            this.btnMillingSchedule.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMillingSchedule.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnMillingSchedule.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(143)))), ((int)(((byte)(168)))));
            this.btnMillingSchedule.Location = new System.Drawing.Point(0, 124);
            this.btnMillingSchedule.Name = "btnMillingSchedule";
            this.btnMillingSchedule.Padding = new System.Windows.Forms.Padding(15, 0, 0, 0);
            this.btnMillingSchedule.Size = new System.Drawing.Size(220, 42);
            this.btnMillingSchedule.TabIndex = 2;
            this.btnMillingSchedule.Text = "🌾  Milling Schedule";
            this.btnMillingSchedule.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnMillingSchedule.Click += new System.EventHandler(this.btnMillingSchedule_Click);
            // 
            // btnInventory
            // 
            this.btnInventory.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnInventory.FlatAppearance.BorderSize = 0;
            this.btnInventory.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnInventory.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnInventory.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(143)))), ((int)(((byte)(168)))));
            this.btnInventory.Location = new System.Drawing.Point(0, 166);
            this.btnInventory.Name = "btnInventory";
            this.btnInventory.Padding = new System.Windows.Forms.Padding(15, 0, 0, 0);
            this.btnInventory.Size = new System.Drawing.Size(220, 42);
            this.btnInventory.TabIndex = 3;
            this.btnInventory.Text = "📦  Inventory";
            this.btnInventory.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnInventory.Click += new System.EventHandler(this.btnInventory_Click);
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
            this.pnlUserInfo.TabIndex = 4;
            // 
            // lblUsername
            // 
            this.lblUsername.AutoSize = true;
            this.lblUsername.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblUsername.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(234)))), ((int)(((byte)(240)))));
            this.lblUsername.Location = new System.Drawing.Point(12, 8);
            this.lblUsername.Name = "lblUsername";
            this.lblUsername.Size = new System.Drawing.Size(33, 15);
            this.lblUsername.TabIndex = 0;
            this.lblUsername.Text = "staff";
            // 
            // lblRole
            // 
            this.lblRole.AutoSize = true;
            this.lblRole.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblRole.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(143)))), ((int)(((byte)(168)))));
            this.lblRole.Location = new System.Drawing.Point(12, 24);
            this.lblRole.Name = "lblRole";
            this.lblRole.Size = new System.Drawing.Size(31, 13);
            this.lblRole.TabIndex = 1;
            this.lblRole.Text = "Staff";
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
            this.pnlDashboard.Controls.Add(this.pnlRecentMilling);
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
            this.lblCard1Label.Size = new System.Drawing.Size(71, 13);
            this.lblCard1Label.TabIndex = 0;
            this.lblCard1Label.Text = "TOTAL STOCK";
            // 
            // lblCard1Value
            // 
            this.lblCard1Value.AutoSize = true;
            this.lblCard1Value.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblCard1Value.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(234)))), ((int)(((byte)(240)))));
            this.lblCard1Value.Location = new System.Drawing.Point(12, 38);
            this.lblCard1Value.Name = "lblCard1Value";
            this.lblCard1Value.Size = new System.Drawing.Size(63, 32);
            this.lblCard1Value.TabIndex = 1;
            this.lblCard1Value.Text = "0 kg";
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
            this.lblCard2Label.Size = new System.Drawing.Size(95, 13);
            this.lblCard2Label.TabIndex = 0;
            this.lblCard2Label.Text = "TOTAL PRODUCTS";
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
            this.lblCard3Label.Size = new System.Drawing.Size(117, 13);
            this.lblCard3Label.TabIndex = 0;
            this.lblCard3Label.Text = "PENDING SCHEDULES";
            // 
            // lblCard3Value
            // 
            this.lblCard3Value.AutoSize = true;
            this.lblCard3Value.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblCard3Value.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(234)))), ((int)(((byte)(240)))));
            this.lblCard3Value.Location = new System.Drawing.Point(12, 38);
            this.lblCard3Value.Name = "lblCard3Value";
            this.lblCard3Value.Size = new System.Drawing.Size(28, 32);
            this.lblCard3Value.TabIndex = 1;
            this.lblCard3Value.Text = "0";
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
            this.lblCard4Label.Size = new System.Drawing.Size(100, 13);
            this.lblCard4Label.TabIndex = 0;
            this.lblCard4Label.Text = "LOW STOCK ITEMS";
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
            this.dgvLowStock.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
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
            this.dgvLowStock.RowHeadersVisible = false;
            this.dgvLowStock.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvLowStock.Size = new System.Drawing.Size(366, 295);
            this.dgvLowStock.TabIndex = 2;
            // 
            // pnlRecentMilling
            // 
            this.pnlRecentMilling.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlRecentMilling.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(29)))), ((int)(((byte)(39)))));
            this.pnlRecentMilling.Controls.Add(this.lblRecentMillingTitle);
            this.pnlRecentMilling.Controls.Add(this.lblRecentMillingSub);
            this.pnlRecentMilling.Controls.Add(this.dgvRecentMilling);
            this.pnlRecentMilling.Location = new System.Drawing.Point(434, 140);
            this.pnlRecentMilling.Name = "pnlRecentMilling";
            this.pnlRecentMilling.Size = new System.Drawing.Size(410, 370);
            this.pnlRecentMilling.TabIndex = 5;
            // 
            // lblRecentMillingTitle
            // 
            this.lblRecentMillingTitle.AutoSize = true;
            this.lblRecentMillingTitle.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold);
            this.lblRecentMillingTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(200)))), ((int)(((byte)(66)))));
            this.lblRecentMillingTitle.Location = new System.Drawing.Point(12, 14);
            this.lblRecentMillingTitle.Name = "lblRecentMillingTitle";
            this.lblRecentMillingTitle.Size = new System.Drawing.Size(161, 13);
            this.lblRecentMillingTitle.TabIndex = 0;
            this.lblRecentMillingTitle.Text = "RECENT MILLING SCHEDULES";
            // 
            // lblRecentMillingSub
            // 
            this.lblRecentMillingSub.AutoSize = true;
            this.lblRecentMillingSub.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblRecentMillingSub.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(143)))), ((int)(((byte)(168)))));
            this.lblRecentMillingSub.Location = new System.Drawing.Point(12, 34);
            this.lblRecentMillingSub.Name = "lblRecentMillingSub";
            this.lblRecentMillingSub.Size = new System.Drawing.Size(100, 13);
            this.lblRecentMillingSub.TabIndex = 1;
            this.lblRecentMillingSub.Text = "Latest 5 schedules";
            // 
            // dgvRecentMilling
            // 
            this.dgvRecentMilling.AllowUserToAddRows = false;
            this.dgvRecentMilling.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvRecentMilling.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(29)))), ((int)(((byte)(39)))));
            this.dgvRecentMilling.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvRecentMilling.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(29)))), ((int)(((byte)(39)))));
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Segoe UI", 9F);
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(234)))), ((int)(((byte)(240)))));
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(42)))), ((int)(((byte)(60)))));
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(234)))), ((int)(((byte)(240)))));
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvRecentMilling.DefaultCellStyle = dataGridViewCellStyle3;
            this.dgvRecentMilling.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(51)))), ((int)(((byte)(71)))));
            this.dgvRecentMilling.Location = new System.Drawing.Point(12, 58);
            this.dgvRecentMilling.Name = "dgvRecentMilling";
            this.dgvRecentMilling.RowHeadersVisible = false;
            this.dgvRecentMilling.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvRecentMilling.Size = new System.Drawing.Size(386, 295);
            this.dgvRecentMilling.TabIndex = 2;
            // 
            // pnlMillingSchedule
            // 
            this.pnlMillingSchedule.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(17)))), ((int)(((byte)(23)))));
            this.pnlMillingSchedule.Controls.Add(this.pnlMillingTop);
            this.pnlMillingSchedule.Controls.Add(this.pnlMillingGrid);
            this.pnlMillingSchedule.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlMillingSchedule.Location = new System.Drawing.Point(220, 89);
            this.pnlMillingSchedule.Name = "pnlMillingSchedule";
            this.pnlMillingSchedule.Size = new System.Drawing.Size(864, 532);
            this.pnlMillingSchedule.TabIndex = 4;
            this.pnlMillingSchedule.Visible = false;
            // 
            // pnlMillingTop
            // 
            this.pnlMillingTop.Controls.Add(this.btnAddMilling);
            this.pnlMillingTop.Controls.Add(this.lblMillingCount);
            this.pnlMillingTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlMillingTop.Location = new System.Drawing.Point(0, 0);
            this.pnlMillingTop.Name = "pnlMillingTop";
            this.pnlMillingTop.Size = new System.Drawing.Size(864, 60);
            this.pnlMillingTop.TabIndex = 0;
            // 
            // btnAddMilling
            // 
            this.btnAddMilling.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(200)))), ((int)(((byte)(66)))));
            this.btnAddMilling.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAddMilling.FlatAppearance.BorderSize = 0;
            this.btnAddMilling.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddMilling.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnAddMilling.ForeColor = System.Drawing.Color.Black;
            this.btnAddMilling.Location = new System.Drawing.Point(20, 12);
            this.btnAddMilling.Name = "btnAddMilling";
            this.btnAddMilling.Size = new System.Drawing.Size(140, 36);
            this.btnAddMilling.TabIndex = 0;
            this.btnAddMilling.Text = "+ Add Schedule";
            this.btnAddMilling.UseVisualStyleBackColor = false;
            this.btnAddMilling.Click += new System.EventHandler(this.btnAddMilling_Click);
            // 
            // lblMillingCount
            // 
            this.lblMillingCount.AutoSize = true;
            this.lblMillingCount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(143)))), ((int)(((byte)(168)))));
            this.lblMillingCount.Location = new System.Drawing.Point(175, 22);
            this.lblMillingCount.Name = "lblMillingCount";
            this.lblMillingCount.Size = new System.Drawing.Size(101, 15);
            this.lblMillingCount.TabIndex = 1;
            this.lblMillingCount.Text = "Total Schedules: 0";
            // 
            // pnlMillingGrid
            // 
            this.pnlMillingGrid.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlMillingGrid.Controls.Add(this.dgvMillingSchedule);
            this.pnlMillingGrid.Location = new System.Drawing.Point(0, 0);
            this.pnlMillingGrid.Name = "pnlMillingGrid";
            this.pnlMillingGrid.Padding = new System.Windows.Forms.Padding(20, 10, 20, 20);
            this.pnlMillingGrid.Size = new System.Drawing.Size(864, 532);
            this.pnlMillingGrid.TabIndex = 1;
            // 
            // dgvMillingSchedule
            // 
            this.dgvMillingSchedule.AllowUserToAddRows = false;
            this.dgvMillingSchedule.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(29)))), ((int)(((byte)(39)))));
            this.dgvMillingSchedule.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvMillingSchedule.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(29)))), ((int)(((byte)(39)))));
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Segoe UI", 9F);
            dataGridViewCellStyle4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(234)))), ((int)(((byte)(240)))));
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(42)))), ((int)(((byte)(60)))));
            dataGridViewCellStyle4.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(234)))), ((int)(((byte)(240)))));
            dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvMillingSchedule.DefaultCellStyle = dataGridViewCellStyle4;
            this.dgvMillingSchedule.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvMillingSchedule.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(51)))), ((int)(((byte)(71)))));
            this.dgvMillingSchedule.Location = new System.Drawing.Point(20, 10);
            this.dgvMillingSchedule.Name = "dgvMillingSchedule";
            this.dgvMillingSchedule.ReadOnly = true;
            this.dgvMillingSchedule.RowHeadersVisible = false;
            this.dgvMillingSchedule.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvMillingSchedule.Size = new System.Drawing.Size(824, 502);
            this.dgvMillingSchedule.TabIndex = 0;
            // 
            // pnlAddMilling
            // 
            this.pnlAddMilling.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(38)))), ((int)(((byte)(58)))));
            this.pnlAddMilling.Controls.Add(this.lblAddMillingTitle);
            this.pnlAddMilling.Controls.Add(this.lblMCustName);
            this.pnlAddMilling.Controls.Add(this.txtMCustName);
            this.pnlAddMilling.Controls.Add(this.lblMAddress);
            this.pnlAddMilling.Controls.Add(this.txtMAddress);
            this.pnlAddMilling.Controls.Add(this.lblMContact);
            this.pnlAddMilling.Controls.Add(this.txtMContact);
            this.pnlAddMilling.Controls.Add(this.lblMDate);
            this.pnlAddMilling.Controls.Add(this.dtpMDate);
            this.pnlAddMilling.Controls.Add(this.lblDeliveryDate);
            this.pnlAddMilling.Controls.Add(this.dtpDeliveryDate);
            this.pnlAddMilling.Controls.Add(this.lblMType);
            this.pnlAddMilling.Controls.Add(this.cmbMType);
            this.pnlAddMilling.Controls.Add(this.lblMQty);
            this.pnlAddMilling.Controls.Add(this.txtMQty);
            this.pnlAddMilling.Controls.Add(this.btnSaveMilling);
            this.pnlAddMilling.Controls.Add(this.btnCancelMilling);
            this.pnlAddMilling.Location = new System.Drawing.Point(322, 89);
            this.pnlAddMilling.Name = "pnlAddMilling";
            this.pnlAddMilling.Size = new System.Drawing.Size(440, 500);
            this.pnlAddMilling.TabIndex = 8;
            this.pnlAddMilling.Visible = false;
            // 
            // lblAddMillingTitle
            // 
            this.lblAddMillingTitle.AutoSize = true;
            this.lblAddMillingTitle.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblAddMillingTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(200)))), ((int)(((byte)(66)))));
            this.lblAddMillingTitle.Location = new System.Drawing.Point(20, 20);
            this.lblAddMillingTitle.Name = "lblAddMillingTitle";
            this.lblAddMillingTitle.Size = new System.Drawing.Size(171, 20);
            this.lblAddMillingTitle.TabIndex = 0;
            this.lblAddMillingTitle.Text = "+ Add Milling Schedule";
            // 
            // lblMCustName
            // 
            this.lblMCustName.AutoSize = true;
            this.lblMCustName.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.lblMCustName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(143)))), ((int)(((byte)(168)))));
            this.lblMCustName.Location = new System.Drawing.Point(20, 60);
            this.lblMCustName.Name = "lblMCustName";
            this.lblMCustName.Size = new System.Drawing.Size(103, 13);
            this.lblMCustName.TabIndex = 1;
            this.lblMCustName.Text = "CUSTOMER NAME";
            // 
            // txtMCustName
            // 
            this.txtMCustName.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(29)))), ((int)(((byte)(39)))));
            this.txtMCustName.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtMCustName.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtMCustName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(234)))), ((int)(((byte)(240)))));
            this.txtMCustName.Location = new System.Drawing.Point(20, 78);
            this.txtMCustName.Name = "txtMCustName";
            this.txtMCustName.Size = new System.Drawing.Size(400, 18);
            this.txtMCustName.TabIndex = 2;
            // 
            // lblMAddress
            // 
            this.lblMAddress.AutoSize = true;
            this.lblMAddress.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.lblMAddress.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(143)))), ((int)(((byte)(168)))));
            this.lblMAddress.Location = new System.Drawing.Point(20, 112);
            this.lblMAddress.Name = "lblMAddress";
            this.lblMAddress.Size = new System.Drawing.Size(56, 13);
            this.lblMAddress.TabIndex = 3;
            this.lblMAddress.Text = "ADDRESS";
            // 
            // txtMAddress
            // 
            this.txtMAddress.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(29)))), ((int)(((byte)(39)))));
            this.txtMAddress.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtMAddress.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtMAddress.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(234)))), ((int)(((byte)(240)))));
            this.txtMAddress.Location = new System.Drawing.Point(20, 130);
            this.txtMAddress.Name = "txtMAddress";
            this.txtMAddress.Size = new System.Drawing.Size(400, 18);
            this.txtMAddress.TabIndex = 4;
            // 
            // lblMContact
            // 
            this.lblMContact.AutoSize = true;
            this.lblMContact.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.lblMContact.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(143)))), ((int)(((byte)(168)))));
            this.lblMContact.Location = new System.Drawing.Point(20, 164);
            this.lblMContact.Name = "lblMContact";
            this.lblMContact.Size = new System.Drawing.Size(108, 13);
            this.lblMContact.TabIndex = 5;
            this.lblMContact.Text = "CONTACT NUMBER";
            // 
            // txtMContact
            // 
            this.txtMContact.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(29)))), ((int)(((byte)(39)))));
            this.txtMContact.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtMContact.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtMContact.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(234)))), ((int)(((byte)(240)))));
            this.txtMContact.Location = new System.Drawing.Point(20, 182);
            this.txtMContact.Name = "txtMContact";
            this.txtMContact.Size = new System.Drawing.Size(400, 18);
            this.txtMContact.TabIndex = 6;
            // 
            // lblMDate
            // 
            this.lblMDate.AutoSize = true;
            this.lblMDate.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.lblMDate.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(143)))), ((int)(((byte)(168)))));
            this.lblMDate.Location = new System.Drawing.Point(20, 216);
            this.lblMDate.Name = "lblMDate";
            this.lblMDate.Size = new System.Drawing.Size(82, 13);
            this.lblMDate.TabIndex = 7;
            this.lblMDate.Text = "MILLING DATE";
            // 
            // dtpMDate
            // 
            this.dtpMDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpMDate.Location = new System.Drawing.Point(20, 234);
            this.dtpMDate.Name = "dtpMDate";
            this.dtpMDate.Size = new System.Drawing.Size(190, 23);
            this.dtpMDate.TabIndex = 8;
            // 
            // lblDeliveryDate
            // 
            this.lblDeliveryDate.AutoSize = true;
            this.lblDeliveryDate.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.lblDeliveryDate.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(143)))), ((int)(((byte)(168)))));
            this.lblDeliveryDate.Location = new System.Drawing.Point(230, 216);
            this.lblDeliveryDate.Name = "lblDeliveryDate";
            this.lblDeliveryDate.Size = new System.Drawing.Size(92, 13);
            this.lblDeliveryDate.TabIndex = 15;
            this.lblDeliveryDate.Text = "DELIVERY DATE";
            // 
            // dtpDeliveryDate
            // 
            this.dtpDeliveryDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpDeliveryDate.Location = new System.Drawing.Point(230, 234);
            this.dtpDeliveryDate.Name = "dtpDeliveryDate";
            this.dtpDeliveryDate.Size = new System.Drawing.Size(190, 23);
            this.dtpDeliveryDate.TabIndex = 9;
            // 
            // lblMType
            // 
            this.lblMType.AutoSize = true;
            this.lblMType.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.lblMType.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(143)))), ((int)(((byte)(168)))));
            this.lblMType.Location = new System.Drawing.Point(20, 272);
            this.lblMType.Name = "lblMType";
            this.lblMType.Size = new System.Drawing.Size(82, 13);
            this.lblMType.TabIndex = 10;
            this.lblMType.Text = "MILLING TYPE";
            // 
            // cmbMType
            // 
            this.cmbMType.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(29)))), ((int)(((byte)(39)))));
            this.cmbMType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbMType.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(234)))), ((int)(((byte)(240)))));
            this.cmbMType.Items.AddRange(new object[] {
            "Glutinous",
            "Jasmine",
            "Regular",
            "Premium",
            "Aromatic"});
            this.cmbMType.Location = new System.Drawing.Point(20, 290);
            this.cmbMType.Name = "cmbMType";
            this.cmbMType.Size = new System.Drawing.Size(400, 23);
            this.cmbMType.TabIndex = 11;
            // 
            // lblMQty
            // 
            this.lblMQty.AutoSize = true;
            this.lblMQty.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.lblMQty.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(143)))), ((int)(((byte)(168)))));
            this.lblMQty.Location = new System.Drawing.Point(20, 328);
            this.lblMQty.Name = "lblMQty";
            this.lblMQty.Size = new System.Drawing.Size(137, 13);
            this.lblMQty.TabIndex = 12;
            this.lblMQty.Text = "MILLING QUANTITY (KG)";
            // 
            // txtMQty
            // 
            this.txtMQty.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(29)))), ((int)(((byte)(39)))));
            this.txtMQty.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtMQty.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtMQty.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(234)))), ((int)(((byte)(240)))));
            this.txtMQty.Location = new System.Drawing.Point(20, 346);
            this.txtMQty.Name = "txtMQty";
            this.txtMQty.Size = new System.Drawing.Size(400, 18);
            this.txtMQty.TabIndex = 13;
            // 
            // btnSaveMilling
            // 
            this.btnSaveMilling.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(200)))), ((int)(((byte)(66)))));
            this.btnSaveMilling.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSaveMilling.FlatAppearance.BorderSize = 0;
            this.btnSaveMilling.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSaveMilling.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnSaveMilling.ForeColor = System.Drawing.Color.Black;
            this.btnSaveMilling.Location = new System.Drawing.Point(20, 440);
            this.btnSaveMilling.Name = "btnSaveMilling";
            this.btnSaveMilling.Size = new System.Drawing.Size(180, 36);
            this.btnSaveMilling.TabIndex = 14;
            this.btnSaveMilling.Text = "Save Schedule";
            this.btnSaveMilling.UseVisualStyleBackColor = false;
            this.btnSaveMilling.Click += new System.EventHandler(this.btnSaveMilling_Click);
            // 
            // btnCancelMilling
            // 
            this.btnCancelMilling.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(29)))), ((int)(((byte)(39)))));
            this.btnCancelMilling.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCancelMilling.FlatAppearance.BorderSize = 0;
            this.btnCancelMilling.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancelMilling.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(234)))), ((int)(((byte)(240)))));
            this.btnCancelMilling.Location = new System.Drawing.Point(220, 440);
            this.btnCancelMilling.Name = "btnCancelMilling";
            this.btnCancelMilling.Size = new System.Drawing.Size(180, 36);
            this.btnCancelMilling.TabIndex = 15;
            this.btnCancelMilling.Text = "Cancel";
            this.btnCancelMilling.UseVisualStyleBackColor = false;
            this.btnCancelMilling.Click += new System.EventHandler(this.btnCancelMilling_Click);
            // 
            // pnlInventory
            // 
            this.pnlInventory.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(17)))), ((int)(((byte)(23)))));
            this.pnlInventory.Controls.Add(this.pnlInventoryTop);
            this.pnlInventory.Controls.Add(this.pnlInventoryGrid);
            this.pnlInventory.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlInventory.Location = new System.Drawing.Point(220, 89);
            this.pnlInventory.Name = "pnlInventory";
            this.pnlInventory.Size = new System.Drawing.Size(864, 532);
            this.pnlInventory.TabIndex = 5;
            this.pnlInventory.Visible = false;
            // 
            // pnlInventoryTop
            // 
            this.pnlInventoryTop.Controls.Add(this.btnAddProduct);
            this.pnlInventoryTop.Controls.Add(this.btnRestock);
            this.pnlInventoryTop.Controls.Add(this.lblInventoryCount);
            this.pnlInventoryTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlInventoryTop.Location = new System.Drawing.Point(0, 0);
            this.pnlInventoryTop.Name = "pnlInventoryTop";
            this.pnlInventoryTop.Size = new System.Drawing.Size(864, 60);
            this.pnlInventoryTop.TabIndex = 0;
            // 
            // btnAddProduct
            // 
            this.btnAddProduct.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(200)))), ((int)(((byte)(66)))));
            this.btnAddProduct.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAddProduct.FlatAppearance.BorderSize = 0;
            this.btnAddProduct.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddProduct.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnAddProduct.ForeColor = System.Drawing.Color.Black;
            this.btnAddProduct.Location = new System.Drawing.Point(20, 12);
            this.btnAddProduct.Name = "btnAddProduct";
            this.btnAddProduct.Size = new System.Drawing.Size(130, 36);
            this.btnAddProduct.TabIndex = 0;
            this.btnAddProduct.Text = "+ Add Product";
            this.btnAddProduct.UseVisualStyleBackColor = false;
            this.btnAddProduct.Click += new System.EventHandler(this.btnAddProduct_Click);
            // 
            // btnRestock
            // 
            this.btnRestock.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(42)))), ((int)(((byte)(60)))));
            this.btnRestock.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRestock.FlatAppearance.BorderSize = 0;
            this.btnRestock.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRestock.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnRestock.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(200)))), ((int)(((byte)(66)))));
            this.btnRestock.Location = new System.Drawing.Point(160, 12);
            this.btnRestock.Name = "btnRestock";
            this.btnRestock.Size = new System.Drawing.Size(110, 36);
            this.btnRestock.TabIndex = 1;
            this.btnRestock.Text = "🔄 Restock";
            this.btnRestock.UseVisualStyleBackColor = false;
            this.btnRestock.Click += new System.EventHandler(this.btnRestock_Click);
            // 
            // lblInventoryCount
            // 
            this.lblInventoryCount.AutoSize = true;
            this.lblInventoryCount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(143)))), ((int)(((byte)(168)))));
            this.lblInventoryCount.Location = new System.Drawing.Point(285, 22);
            this.lblInventoryCount.Name = "lblInventoryCount";
            this.lblInventoryCount.Size = new System.Drawing.Size(95, 15);
            this.lblInventoryCount.TabIndex = 2;
            this.lblInventoryCount.Text = "Total Products: 0";
            // 
            // pnlInventoryGrid
            // 
            this.pnlInventoryGrid.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlInventoryGrid.Controls.Add(this.dgvInventory);
            this.pnlInventoryGrid.Location = new System.Drawing.Point(0, 0);
            this.pnlInventoryGrid.Name = "pnlInventoryGrid";
            this.pnlInventoryGrid.Padding = new System.Windows.Forms.Padding(20, 10, 20, 20);
            this.pnlInventoryGrid.Size = new System.Drawing.Size(864, 532);
            this.pnlInventoryGrid.TabIndex = 1;
            // 
            // dgvInventory
            // 
            this.dgvInventory.AllowUserToAddRows = false;
            this.dgvInventory.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(29)))), ((int)(((byte)(39)))));
            this.dgvInventory.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvInventory.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle5.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(29)))), ((int)(((byte)(39)))));
            dataGridViewCellStyle5.Font = new System.Drawing.Font("Segoe UI", 9F);
            dataGridViewCellStyle5.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(234)))), ((int)(((byte)(240)))));
            dataGridViewCellStyle5.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(42)))), ((int)(((byte)(60)))));
            dataGridViewCellStyle5.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(234)))), ((int)(((byte)(240)))));
            dataGridViewCellStyle5.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvInventory.DefaultCellStyle = dataGridViewCellStyle5;
            this.dgvInventory.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvInventory.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(51)))), ((int)(((byte)(71)))));
            this.dgvInventory.Location = new System.Drawing.Point(20, 10);
            this.dgvInventory.Name = "dgvInventory";
            this.dgvInventory.ReadOnly = true;
            this.dgvInventory.RowHeadersVisible = false;
            this.dgvInventory.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvInventory.Size = new System.Drawing.Size(824, 502);
            this.dgvInventory.TabIndex = 0;
            // 
            // pnlAddProduct
            // 
            this.pnlAddProduct.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(38)))), ((int)(((byte)(58)))));
            this.pnlAddProduct.Controls.Add(this.lblAddProductTitle);
            this.pnlAddProduct.Controls.Add(this.lblProdName);
            this.pnlAddProduct.Controls.Add(this.txtProductName);
            this.pnlAddProduct.Controls.Add(this.lblRiceType);
            this.pnlAddProduct.Controls.Add(this.cmbRiceType);
            this.pnlAddProduct.Controls.Add(this.lblStock);
            this.pnlAddProduct.Controls.Add(this.txtStock);
            this.pnlAddProduct.Controls.Add(this.lblPrice);
            this.pnlAddProduct.Controls.Add(this.txtPrice);
            this.pnlAddProduct.Controls.Add(this.lblThreshold);
            this.pnlAddProduct.Controls.Add(this.txtThreshold);
            this.pnlAddProduct.Controls.Add(this.btnSaveProduct);
            this.pnlAddProduct.Controls.Add(this.btnCancelProduct);
            this.pnlAddProduct.Location = new System.Drawing.Point(332, 89);
            this.pnlAddProduct.Name = "pnlAddProduct";
            this.pnlAddProduct.Size = new System.Drawing.Size(420, 400);
            this.pnlAddProduct.TabIndex = 6;
            this.pnlAddProduct.Visible = false;
            // 
            // lblAddProductTitle
            // 
            this.lblAddProductTitle.AutoSize = true;
            this.lblAddProductTitle.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblAddProductTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(200)))), ((int)(((byte)(66)))));
            this.lblAddProductTitle.Location = new System.Drawing.Point(20, 20);
            this.lblAddProductTitle.Name = "lblAddProductTitle";
            this.lblAddProductTitle.Size = new System.Drawing.Size(112, 20);
            this.lblAddProductTitle.TabIndex = 0;
            this.lblAddProductTitle.Text = "+ Add Product";
            // 
            // lblProdName
            // 
            this.lblProdName.AutoSize = true;
            this.lblProdName.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.lblProdName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(143)))), ((int)(((byte)(168)))));
            this.lblProdName.Location = new System.Drawing.Point(20, 60);
            this.lblProdName.Name = "lblProdName";
            this.lblProdName.Size = new System.Drawing.Size(95, 13);
            this.lblProdName.TabIndex = 1;
            this.lblProdName.Text = "PRODUCT NAME";
            // 
            // txtProductName
            // 
            this.txtProductName.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(29)))), ((int)(((byte)(39)))));
            this.txtProductName.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtProductName.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtProductName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(234)))), ((int)(((byte)(240)))));
            this.txtProductName.Location = new System.Drawing.Point(20, 78);
            this.txtProductName.Name = "txtProductName";
            this.txtProductName.Size = new System.Drawing.Size(380, 18);
            this.txtProductName.TabIndex = 2;
            // 
            // lblRiceType
            // 
            this.lblRiceType.AutoSize = true;
            this.lblRiceType.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.lblRiceType.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(143)))), ((int)(((byte)(168)))));
            this.lblRiceType.Location = new System.Drawing.Point(20, 112);
            this.lblRiceType.Name = "lblRiceType";
            this.lblRiceType.Size = new System.Drawing.Size(59, 13);
            this.lblRiceType.TabIndex = 3;
            this.lblRiceType.Text = "RICE TYPE";
            // 
            // cmbRiceType
            // 
            this.cmbRiceType.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(29)))), ((int)(((byte)(39)))));
            this.cmbRiceType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbRiceType.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(234)))), ((int)(((byte)(240)))));
            this.cmbRiceType.Items.AddRange(new object[] {
            "Regular",
            "Premium",
            "Jasmine",
            "Aromatic",
            "Glutinous"});
            this.cmbRiceType.Location = new System.Drawing.Point(20, 130);
            this.cmbRiceType.Name = "cmbRiceType";
            this.cmbRiceType.Size = new System.Drawing.Size(380, 23);
            this.cmbRiceType.TabIndex = 4;
            // 
            // lblStock
            // 
            this.lblStock.AutoSize = true;
            this.lblStock.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.lblStock.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(143)))), ((int)(((byte)(168)))));
            this.lblStock.Location = new System.Drawing.Point(20, 166);
            this.lblStock.Name = "lblStock";
            this.lblStock.Size = new System.Drawing.Size(67, 13);
            this.lblStock.TabIndex = 5;
            this.lblStock.Text = "STOCK (KG)";
            // 
            // txtStock
            // 
            this.txtStock.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(29)))), ((int)(((byte)(39)))));
            this.txtStock.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtStock.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtStock.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(234)))), ((int)(((byte)(240)))));
            this.txtStock.Location = new System.Drawing.Point(20, 184);
            this.txtStock.Name = "txtStock";
            this.txtStock.Size = new System.Drawing.Size(175, 18);
            this.txtStock.TabIndex = 6;
            // 
            // lblPrice
            // 
            this.lblPrice.AutoSize = true;
            this.lblPrice.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.lblPrice.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(143)))), ((int)(((byte)(168)))));
            this.lblPrice.Location = new System.Drawing.Point(215, 166);
            this.lblPrice.Name = "lblPrice";
            this.lblPrice.Size = new System.Drawing.Size(96, 13);
            this.lblPrice.TabIndex = 7;
            this.lblPrice.Text = "PRICE PER KG (₱)";
            // 
            // txtPrice
            // 
            this.txtPrice.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(29)))), ((int)(((byte)(39)))));
            this.txtPrice.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtPrice.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtPrice.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(234)))), ((int)(((byte)(240)))));
            this.txtPrice.Location = new System.Drawing.Point(215, 184);
            this.txtPrice.Name = "txtPrice";
            this.txtPrice.Size = new System.Drawing.Size(185, 18);
            this.txtPrice.TabIndex = 8;
            // 
            // lblThreshold
            // 
            this.lblThreshold.AutoSize = true;
            this.lblThreshold.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.lblThreshold.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(143)))), ((int)(((byte)(168)))));
            this.lblThreshold.Location = new System.Drawing.Point(20, 218);
            this.lblThreshold.Name = "lblThreshold";
            this.lblThreshold.Size = new System.Drawing.Size(161, 13);
            this.lblThreshold.TabIndex = 9;
            this.lblThreshold.Text = "LOW STOCK THRESHOLD (KG)";
            // 
            // txtThreshold
            // 
            this.txtThreshold.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(29)))), ((int)(((byte)(39)))));
            this.txtThreshold.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtThreshold.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtThreshold.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(234)))), ((int)(((byte)(240)))));
            this.txtThreshold.Location = new System.Drawing.Point(20, 236);
            this.txtThreshold.Name = "txtThreshold";
            this.txtThreshold.Size = new System.Drawing.Size(380, 18);
            this.txtThreshold.TabIndex = 10;
            // 
            // btnSaveProduct
            // 
            this.btnSaveProduct.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(200)))), ((int)(((byte)(66)))));
            this.btnSaveProduct.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSaveProduct.FlatAppearance.BorderSize = 0;
            this.btnSaveProduct.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSaveProduct.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnSaveProduct.ForeColor = System.Drawing.Color.Black;
            this.btnSaveProduct.Location = new System.Drawing.Point(20, 330);
            this.btnSaveProduct.Name = "btnSaveProduct";
            this.btnSaveProduct.Size = new System.Drawing.Size(180, 36);
            this.btnSaveProduct.TabIndex = 11;
            this.btnSaveProduct.Text = "Save Product";
            this.btnSaveProduct.UseVisualStyleBackColor = false;
            this.btnSaveProduct.Click += new System.EventHandler(this.btnSaveProduct_Click);
            // 
            // btnCancelProduct
            // 
            this.btnCancelProduct.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(29)))), ((int)(((byte)(39)))));
            this.btnCancelProduct.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCancelProduct.FlatAppearance.BorderSize = 0;
            this.btnCancelProduct.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancelProduct.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(234)))), ((int)(((byte)(240)))));
            this.btnCancelProduct.Location = new System.Drawing.Point(220, 330);
            this.btnCancelProduct.Name = "btnCancelProduct";
            this.btnCancelProduct.Size = new System.Drawing.Size(180, 36);
            this.btnCancelProduct.TabIndex = 12;
            this.btnCancelProduct.Text = "Cancel";
            this.btnCancelProduct.UseVisualStyleBackColor = false;
            this.btnCancelProduct.Click += new System.EventHandler(this.btnCancelProduct_Click);
            // 
            // pnlRestock
            // 
            this.pnlRestock.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(38)))), ((int)(((byte)(58)))));
            this.pnlRestock.Controls.Add(this.lblRestockTitle);
            this.pnlRestock.Controls.Add(this.lblRestockProduct);
            this.pnlRestock.Controls.Add(this.cmbRestockProduct);
            this.pnlRestock.Controls.Add(this.lblRestockQty);
            this.pnlRestock.Controls.Add(this.txtRestockQty);
            this.pnlRestock.Controls.Add(this.btnSaveRestock);
            this.pnlRestock.Controls.Add(this.btnCancelRestock);
            this.pnlRestock.Location = new System.Drawing.Point(362, 200);
            this.pnlRestock.Name = "pnlRestock";
            this.pnlRestock.Size = new System.Drawing.Size(360, 220);
            this.pnlRestock.TabIndex = 7;
            this.pnlRestock.Visible = false;
            // 
            // lblRestockTitle
            // 
            this.lblRestockTitle.AutoSize = true;
            this.lblRestockTitle.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblRestockTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(200)))), ((int)(((byte)(66)))));
            this.lblRestockTitle.Location = new System.Drawing.Point(20, 20);
            this.lblRestockTitle.Name = "lblRestockTitle";
            this.lblRestockTitle.Size = new System.Drawing.Size(149, 20);
            this.lblRestockTitle.TabIndex = 0;
            this.lblRestockTitle.Text = "🔄 Restock Product";
            // 
            // lblRestockProduct
            // 
            this.lblRestockProduct.AutoSize = true;
            this.lblRestockProduct.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.lblRestockProduct.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(143)))), ((int)(((byte)(168)))));
            this.lblRestockProduct.Location = new System.Drawing.Point(20, 60);
            this.lblRestockProduct.Name = "lblRestockProduct";
            this.lblRestockProduct.Size = new System.Drawing.Size(98, 13);
            this.lblRestockProduct.TabIndex = 1;
            this.lblRestockProduct.Text = "SELECT PRODUCT";
            // 
            // cmbRestockProduct
            // 
            this.cmbRestockProduct.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(29)))), ((int)(((byte)(39)))));
            this.cmbRestockProduct.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbRestockProduct.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(234)))), ((int)(((byte)(240)))));
            this.cmbRestockProduct.Location = new System.Drawing.Point(20, 78);
            this.cmbRestockProduct.Name = "cmbRestockProduct";
            this.cmbRestockProduct.Size = new System.Drawing.Size(320, 23);
            this.cmbRestockProduct.TabIndex = 2;
            // 
            // lblRestockQty
            // 
            this.lblRestockQty.AutoSize = true;
            this.lblRestockQty.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.lblRestockQty.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(143)))), ((int)(((byte)(168)))));
            this.lblRestockQty.Location = new System.Drawing.Point(20, 114);
            this.lblRestockQty.Name = "lblRestockQty";
            this.lblRestockQty.Size = new System.Drawing.Size(115, 13);
            this.lblRestockQty.TabIndex = 3;
            this.lblRestockQty.Text = "ADD QUANTITY (KG)";
            // 
            // txtRestockQty
            // 
            this.txtRestockQty.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(29)))), ((int)(((byte)(39)))));
            this.txtRestockQty.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtRestockQty.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtRestockQty.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(234)))), ((int)(((byte)(240)))));
            this.txtRestockQty.Location = new System.Drawing.Point(20, 132);
            this.txtRestockQty.Name = "txtRestockQty";
            this.txtRestockQty.Size = new System.Drawing.Size(320, 18);
            this.txtRestockQty.TabIndex = 4;
            // 
            // btnSaveRestock
            // 
            this.btnSaveRestock.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(200)))), ((int)(((byte)(66)))));
            this.btnSaveRestock.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSaveRestock.FlatAppearance.BorderSize = 0;
            this.btnSaveRestock.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSaveRestock.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnSaveRestock.ForeColor = System.Drawing.Color.Black;
            this.btnSaveRestock.Location = new System.Drawing.Point(20, 165);
            this.btnSaveRestock.Name = "btnSaveRestock";
            this.btnSaveRestock.Size = new System.Drawing.Size(150, 36);
            this.btnSaveRestock.TabIndex = 5;
            this.btnSaveRestock.Text = "Save";
            this.btnSaveRestock.UseVisualStyleBackColor = false;
            this.btnSaveRestock.Click += new System.EventHandler(this.btnSaveRestock_Click);
            // 
            // btnCancelRestock
            // 
            this.btnCancelRestock.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(29)))), ((int)(((byte)(39)))));
            this.btnCancelRestock.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCancelRestock.FlatAppearance.BorderSize = 0;
            this.btnCancelRestock.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancelRestock.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(234)))), ((int)(((byte)(240)))));
            this.btnCancelRestock.Location = new System.Drawing.Point(190, 165);
            this.btnCancelRestock.Name = "btnCancelRestock";
            this.btnCancelRestock.Size = new System.Drawing.Size(150, 36);
            this.btnCancelRestock.TabIndex = 6;
            this.btnCancelRestock.Text = "Cancel";
            this.btnCancelRestock.UseVisualStyleBackColor = false;
            this.btnCancelRestock.Click += new System.EventHandler(this.btnCancelRestock_Click);
            // 
            // clockTimer
            // 
            this.clockTimer.Interval = 1000;
            this.clockTimer.Tick += new System.EventHandler(this.clockTimer_Tick);
            // 
            // StaffForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(17)))), ((int)(((byte)(23)))));
            this.ClientSize = new System.Drawing.Size(1084, 621);
            this.Controls.Add(this.pnlDashboard);
            this.Controls.Add(this.pnlMillingSchedule);
            this.Controls.Add(this.pnlInventory);
            this.Controls.Add(this.pnlTopBar);
            this.Controls.Add(this.pnlSidebar);
            this.Controls.Add(this.pnlTitleBar);
            this.Controls.Add(this.pnlAddProduct);
            this.Controls.Add(this.pnlRestock);
            this.Controls.Add(this.pnlAddMilling);
            this.Controls.Add(this.pnlLogoutConfirm);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.Name = "StaffForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "RiceFlow: Integrated POS and Stock Management System";
            this.Load += new System.EventHandler(this.StaffForm_Load);
            this.Resize += new System.EventHandler(this.StaffForm_Resize);
            this.pnlSidebar.ResumeLayout(false);
            this.pnlLogo.ResumeLayout(false);
            this.pnlLogo.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picsideLogo)).EndInit();
            this.pnlUserInfo.ResumeLayout(false);
            this.pnlUserInfo.PerformLayout();
            this.pnlTitleBar.ResumeLayout(false);
            this.pnlTitleBar.PerformLayout();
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
            this.pnlRecentMilling.ResumeLayout(false);
            this.pnlRecentMilling.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRecentMilling)).EndInit();
            this.pnlMillingSchedule.ResumeLayout(false);
            this.pnlMillingTop.ResumeLayout(false);
            this.pnlMillingTop.PerformLayout();
            this.pnlMillingGrid.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvMillingSchedule)).EndInit();
            this.pnlAddMilling.ResumeLayout(false);
            this.pnlAddMilling.PerformLayout();
            this.pnlInventory.ResumeLayout(false);
            this.pnlInventoryTop.ResumeLayout(false);
            this.pnlInventoryTop.PerformLayout();
            this.pnlInventoryGrid.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvInventory)).EndInit();
            this.pnlAddProduct.ResumeLayout(false);
            this.pnlAddProduct.PerformLayout();
            this.pnlRestock.ResumeLayout(false);
            this.pnlRestock.PerformLayout();
            this.ResumeLayout(false);
        }
        #endregion

        private System.Windows.Forms.Panel pnlSidebar;
        private System.Windows.Forms.Panel pnlLogo;
        private System.Windows.Forms.PictureBox picsideLogo;
        private System.Windows.Forms.Label lblBrandName;
        private System.Windows.Forms.Label lblBrandTag;
        private System.Windows.Forms.Button btnDashboard;
        private System.Windows.Forms.Button btnMillingSchedule;
        private System.Windows.Forms.Button btnInventory;
        private System.Windows.Forms.Panel pnlUserInfo;
        private System.Windows.Forms.Label lblUsername;
        private System.Windows.Forms.Label lblRole;
        private System.Windows.Forms.Button btnLogout;
        private System.Windows.Forms.Panel pnlTitleBar;
        private System.Windows.Forms.Label lblTitleBar;
        private System.Windows.Forms.Button btnMinimize;
        private System.Windows.Forms.Button btnMaximize;
        private System.Windows.Forms.Button btnClose;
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
        private System.Windows.Forms.Panel pnlRecentMilling;
        private System.Windows.Forms.Label lblRecentMillingTitle;
        private System.Windows.Forms.Label lblRecentMillingSub;
        private System.Windows.Forms.DataGridView dgvRecentMilling;
        private System.Windows.Forms.Panel pnlLowStock;
        private System.Windows.Forms.Label lblLowStockTitle;
        private System.Windows.Forms.Label lblLowStockSub;
        private System.Windows.Forms.DataGridView dgvLowStock;
        private System.Windows.Forms.Panel pnlMillingSchedule;
        private System.Windows.Forms.Panel pnlMillingTop;
        private System.Windows.Forms.Button btnAddMilling;
        private System.Windows.Forms.Label lblMillingCount;
        private System.Windows.Forms.Panel pnlMillingGrid;
        private System.Windows.Forms.DataGridView dgvMillingSchedule;
        private System.Windows.Forms.Panel pnlAddMilling;
        private System.Windows.Forms.Label lblAddMillingTitle;
        private System.Windows.Forms.Label lblMCustName;
        private System.Windows.Forms.TextBox txtMCustName;
        private System.Windows.Forms.Label lblMAddress;
        private System.Windows.Forms.TextBox txtMAddress;
        private System.Windows.Forms.Label lblMContact;
        private System.Windows.Forms.TextBox txtMContact;
        private System.Windows.Forms.Label lblMDate;
        private System.Windows.Forms.DateTimePicker dtpMDate;
        private System.Windows.Forms.Label lblDeliveryDate;
        private System.Windows.Forms.DateTimePicker dtpDeliveryDate;
        private System.Windows.Forms.Label lblMType;
        private System.Windows.Forms.ComboBox cmbMType;
        private System.Windows.Forms.Label lblMQty;
        private System.Windows.Forms.TextBox txtMQty;
        private System.Windows.Forms.Button btnSaveMilling;
        private System.Windows.Forms.Button btnCancelMilling;
        private System.Windows.Forms.Panel pnlInventory;
        private System.Windows.Forms.Panel pnlInventoryTop;
        private System.Windows.Forms.Button btnAddProduct;
        private System.Windows.Forms.Button btnRestock;
        private System.Windows.Forms.Label lblInventoryCount;
        private System.Windows.Forms.Panel pnlInventoryGrid;
        private System.Windows.Forms.DataGridView dgvInventory;
        private System.Windows.Forms.Panel pnlAddProduct;
        private System.Windows.Forms.Label lblAddProductTitle;
        private System.Windows.Forms.Label lblProdName;
        private System.Windows.Forms.TextBox txtProductName;
        private System.Windows.Forms.Label lblRiceType;
        private System.Windows.Forms.ComboBox cmbRiceType;
        private System.Windows.Forms.Label lblStock;
        private System.Windows.Forms.TextBox txtStock;
        private System.Windows.Forms.Label lblPrice;
        private System.Windows.Forms.TextBox txtPrice;
        private System.Windows.Forms.Label lblThreshold;
        private System.Windows.Forms.TextBox txtThreshold;
        private System.Windows.Forms.Button btnSaveProduct;
        private System.Windows.Forms.Button btnCancelProduct;
        private System.Windows.Forms.Panel pnlRestock;
        private System.Windows.Forms.Label lblRestockTitle;
        private System.Windows.Forms.Label lblRestockProduct;
        private System.Windows.Forms.ComboBox cmbRestockProduct;
        private System.Windows.Forms.Label lblRestockQty;
        private System.Windows.Forms.TextBox txtRestockQty;
        private System.Windows.Forms.Button btnSaveRestock;
        private System.Windows.Forms.Button btnCancelRestock;
        private System.Windows.Forms.Timer clockTimer;
    }
}