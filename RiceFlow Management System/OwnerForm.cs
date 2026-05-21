using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace RiceFlow_Management_System
{
    public partial class OwnerForm : Form
    {
        private Point dragOffset;
        private int editingUserId = -1;

        public OwnerForm()
        {
            InitializeComponent();
        }

        private void OwnerForm_Load(object sender, EventArgs e)
        {
            clockTimer.Start();
            SetupColumns();
            dgvActivityLog.Columns.Clear();
            dgvActivityLog.Columns.Add("ALTimestamp", "Timestamp");
            dgvActivityLog.Columns.Add("ALUser", "User");
            dgvActivityLog.Columns.Add("ALRole", "Role");
            dgvActivityLog.Columns.Add("ALAction", "Action");
            dgvActivityLog.Columns["ALTimestamp"].Width = 150;
            dgvActivityLog.Columns["ALUser"].Width = 100;
            dgvActivityLog.Columns["ALRole"].Width = 90;
            dgvActivityLog.Columns["ALAction"].Width = 450;

            dgvAccounts.Columns.Clear();
            dgvAccounts.Columns.Add("AccId", "#");
            dgvAccounts.Columns.Add("AccUsername", "Username");
            dgvAccounts.Columns.Add("AccRole", "Role");

            DataGridViewButtonColumn editBtn = new DataGridViewButtonColumn();
            editBtn.Name = "AccEdit";
            editBtn.HeaderText = "Edit";
            editBtn.Text = "Edit";
            editBtn.UseColumnTextForButtonValue = true;
            editBtn.FlatStyle = FlatStyle.Flat;
            editBtn.Width = 70;
            dgvAccounts.Columns.Add(editBtn);

            DataGridViewButtonColumn deleteBtn = new DataGridViewButtonColumn();
            deleteBtn.Name = "AccDelete";
            deleteBtn.HeaderText = "Delete";
            deleteBtn.Text = "Delete";
            deleteBtn.UseColumnTextForButtonValue = true;
            deleteBtn.FlatStyle = FlatStyle.Flat;
            deleteBtn.Width = 70;
            dgvAccounts.Columns.Add(deleteBtn);

            dgvAccounts.Columns["AccId"].Width = 40;
            dgvAccounts.Columns["AccUsername"].Width = 200;
            dgvAccounts.Columns["AccRole"].Width = 150;
            dgvAccounts.ReadOnly = false;
            dgvAccounts.CellClick += dgvAccounts_CellClick;

            LoadAllDataFromDb();
            SetActivePage(btnDashboard, pnlDashboard, "Dashboard", "Overview of business performance");
            RefreshDashboard();

            btnClose.Location = new Point(pnlTitleBar.Width - 32, 0);
            btnMaximize.Location = new Point(pnlTitleBar.Width - 64, 0);
            btnMinimize.Location = new Point(pnlTitleBar.Width - 96, 0);
        }

        private void LoadAllDataFromDb()
        {
            try
            {
                AppData.Products = DataBaseHelper.GetProducts();
                AppData.Schedules = DataBaseHelper.GetMillingSchedules();
                AppData.Orders = DataBaseHelper.GetOrders();
                AppData.Expenses = DataBaseHelper.GetExpenses();
                AppData.Users = DataBaseHelper.GetUsers();
                AppData.ActivityLogs = DataBaseHelper.GetActivityLogs();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to load data from database: " + ex.Message,
                    "DB Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void OwnerForm_Resize(object sender, EventArgs e)
        {
            btnClose.Location = new Point(pnlTitleBar.Width - 32, 0);
            btnMaximize.Location = new Point(pnlTitleBar.Width - 64, 0);
            btnMinimize.Location = new Point(pnlTitleBar.Width - 96, 0);

            int contentWidth = pnlDashboard.Width - 48;
            int cardWidth = (contentWidth - 30) / 4;

            pnlCard1.Size = new Size(cardWidth, 100);
            pnlCard2.Size = new Size(cardWidth, 100);
            pnlCard3.Size = new Size(cardWidth, 100);
            pnlCard4.Size = new Size(cardWidth, 100);

            pnlCard1.Location = new Point(24, 20);
            pnlCard2.Location = new Point(24 + cardWidth + 10, 20);
            pnlCard3.Location = new Point(24 + (cardWidth + 10) * 2, 20);
            pnlCard4.Location = new Point(24 + (cardWidth + 10) * 3, 20);

            pnlLogoutConfirm.Location = new Point(
                pnlSidebar.Width + (this.ClientSize.Width - pnlSidebar.Width - pnlLogoutConfirm.Width) / 2,
                (this.ClientSize.Height - pnlLogoutConfirm.Height) / 2);

            pnlAddExpense.Location = new Point(
                pnlSidebar.Width + (this.ClientSize.Width - pnlSidebar.Width - pnlAddExpense.Width) / 2,
                pnlTitleBar.Height + pnlTopBar.Height + (this.ClientSize.Height - pnlTitleBar.Height - pnlTopBar.Height - pnlAddExpense.Height) / 2);

            pnlAddAccount.Location = new Point(
                pnlSidebar.Width + (this.ClientSize.Width - pnlSidebar.Width - pnlAddAccount.Width) / 2,
                pnlTitleBar.Height + pnlTopBar.Height + (this.ClientSize.Height - pnlTitleBar.Height - pnlTopBar.Height - pnlAddAccount.Height) / 2);

            ResizeChartContainers();
        }

        private void ResizeChartContainers()
        {
            if (pnlChartsRow == null || pnlBarChartContainer == null || pnlPieChartContainer == null) return;

            int totalWidth = pnlReportsGrid.Width - 40;
            int halfWidth = (totalWidth - 10) / 2;
            int chartHeight = 270;

            pnlChartsRow.Size = new Size(totalWidth, chartHeight);

            pnlBarChartContainer.Size = new Size(halfWidth, chartHeight);
            pnlBarChartContainer.Location = new Point(0, 0);

            pnlPieChartContainer.Size = new Size(halfWidth, chartHeight);
            pnlPieChartContainer.Location = new Point(halfWidth + 10, 0);

            chartExpenseBreakdown.Size = new Size(pnlPieChartContainer.Width - 10, chartHeight - 30);

            int productCount = AppData.Products.Count;
            int minChartWidth = pnlBarChartContainer.Width - 10;
            int dynamicWidth = Math.Max(minChartWidth, productCount * 80);
            chartSalesPerProduct.Size = new Size(dynamicWidth, chartHeight - 30);
        }

        private void SetActivePage(Button activeBtn, Panel activePanel, string title, string subtitle)
        {
            pnlDashboard.Visible = false;
            pnlReports.Visible = false;
            pnlExpenses.Visible = false;
            pnlActivityLog.Visible = false;
            pnlAccountManagement.Visible = false;

            foreach (Control ctrl in pnlSidebar.Controls)
            {
                if (ctrl is Button btn)
                {
                    btn.BackColor = Color.FromArgb(26, 29, 39);
                    btn.ForeColor = Color.FromArgb(138, 143, 168);
                }
            }

            activeBtn.BackColor = Color.FromArgb(38, 42, 60);
            activeBtn.ForeColor = Color.FromArgb(245, 200, 66);
            activePanel.Visible = true;
            lblPageTitle.Text = title;
            lblPageSubtitle.Text = subtitle;
        }

        private void SetupColumns()
        {
            dgvRecentTrans.Columns.Clear();
            dgvRecentTrans.Columns.Add("RTCust", "Customer");
            dgvRecentTrans.Columns.Add("RTType", "Milling Type");
            dgvRecentTrans.Columns.Add("RTDate", "Date");
            dgvRecentTrans.Columns.Add("RTStatus", "Status");
            dgvRecentTrans.Columns["RTCust"].Width = 150;
            dgvRecentTrans.Columns["RTType"].Width = 100;
            dgvRecentTrans.Columns["RTDate"].Width = 90;
            dgvRecentTrans.Columns["RTStatus"].Width = 80;

            dgvExpenseList.Columns.Clear();
            dgvExpenseList.Columns.Add("EDate", "Date");
            dgvExpenseList.Columns.Add("ECycle", "Milling Cycle");
            dgvExpenseList.Columns.Add("EType", "Expense Type");
            dgvExpenseList.Columns.Add("EAmount", "Amount (₱)");
            dgvExpenseList.Columns.Add("ENotes", "Notes");
            dgvExpenseList.Columns["EDate"].Width = 100;
            dgvExpenseList.Columns["ECycle"].Width = 110;
            dgvExpenseList.Columns["EType"].Width = 110;
            dgvExpenseList.Columns["EAmount"].Width = 100;
            dgvExpenseList.Columns["ENotes"].Width = 200;

            dgvCustomerSummary.Columns.Clear();
            dgvCustomerSummary.Columns.Add("CSCust", "Customer");
            dgvCustomerSummary.Columns.Add("CSType", "Milling Type");
            dgvCustomerSummary.Columns.Add("CSQty", "Quantity (kg)");
            dgvCustomerSummary.Columns.Add("CSDate", "Date");
            dgvCustomerSummary.Columns.Add("CSStatus", "Status");
            dgvCustomerSummary.Columns["CSCust"].Width = 160;
            dgvCustomerSummary.Columns["CSType"].Width = 110;
            dgvCustomerSummary.Columns["CSQty"].Width = 100;
            dgvCustomerSummary.Columns["CSDate"].Width = 100;
            dgvCustomerSummary.Columns["CSStatus"].Width = 90;
        }

        private void ForceGridLayout()
        {
            pnlReportsGrid.Dock = DockStyle.None;
            pnlReportsGrid.Location = new Point(0, 60);
            pnlReportsGrid.Size = new Size(pnlReports.Width, pnlReports.Height - 60);

            pnlExpensesGrid.Dock = DockStyle.None;
            pnlExpensesGrid.Location = new Point(0, 60);
            pnlExpensesGrid.Size = new Size(pnlExpenses.Width, pnlExpenses.Height - 60);
        }

        private void RefreshDashboard()
        {
            double totalSales = AppData.Orders.Sum(o => o.TotalAmount);
            double salesToday = AppData.Orders.Where(o => o.Date.Date == DateTime.Today).Sum(o => o.TotalAmount);
            double totalExpenses = AppData.Expenses.Sum(ex => ex.Amount);
            double netProfit = totalSales - totalExpenses;
            int trackedCycles = AppData.Schedules.Count;

            lblCard1Value.Text = "₱" + salesToday.ToString("N0");
            lblCard2Value.Text = "₱" + totalExpenses.ToString("N0");
            lblCard3Value.Text = "₱" + netProfit.ToString("N0");
            lblCard4Value.Text = trackedCycles.ToString();

            dgvRecentTrans.Rows.Clear();
            foreach (var s in AppData.Schedules.OrderByDescending(s => s.ScheduleDate).Take(5))
                dgvRecentTrans.Rows.Add(s.Customer.Name, s.MillingType, s.ScheduleDate.ToShortDateString(), s.Status);
        }

        private void RefreshReports()
        {
            dgvCustomerSummary.Rows.Clear();
            foreach (var s in AppData.Schedules.OrderByDescending(s => s.ScheduleDate))
                dgvCustomerSummary.Rows.Add(s.Customer.Name, s.MillingType, s.QuantityKg + " kg", s.ScheduleDate.ToShortDateString(), s.Status);

            ResizeChartContainers();
            PopulateSalesBarChart();
            PopulateExpensePieChart();
        }

        private void PopulateSalesBarChart()
        {
            chartSalesPerProduct.Series.Clear();

            chartSalesPerProduct.ChartAreas[0].BackColor = Color.FromArgb(26, 29, 39);
            chartSalesPerProduct.ChartAreas[0].AxisX.LabelStyle.ForeColor = Color.FromArgb(138, 143, 168);
            chartSalesPerProduct.ChartAreas[0].AxisY.LabelStyle.ForeColor = Color.FromArgb(138, 143, 168);
            chartSalesPerProduct.ChartAreas[0].AxisX.LineColor = Color.FromArgb(46, 51, 71);
            chartSalesPerProduct.ChartAreas[0].AxisY.LineColor = Color.FromArgb(46, 51, 71);
            chartSalesPerProduct.ChartAreas[0].AxisX.MajorGrid.LineColor = Color.FromArgb(46, 51, 71);
            chartSalesPerProduct.ChartAreas[0].AxisY.MajorGrid.LineColor = Color.FromArgb(46, 51, 71);
            chartSalesPerProduct.ChartAreas[0].AxisX.LabelStyle.Angle = -35;
            chartSalesPerProduct.ChartAreas[0].AxisX.Interval = 1;

            var series = new Series("Sales per Product");
            series.ChartType = SeriesChartType.Column;
            series.Color = Color.FromArgb(245, 200, 66);
            series.IsValueShownAsLabel = true;
            series.LabelForeColor = Color.FromArgb(232, 234, 240);
            series["PointWidth"] = "0.6";

            foreach (var p in AppData.Products)
            {
                double total = AppData.Orders.Where(o => o.Product?.Id == p.Id).Sum(o => o.TotalAmount);
                series.Points.AddXY(p.Name, total);
            }

            if (series.Points.Count == 0)
                series.Points.AddXY("No Data", 0);

            chartSalesPerProduct.Series.Add(series);

            int productCount = Math.Max(1, AppData.Products.Count);
            int minWidth = pnlBarChartContainer.Width - 10;
            int dynamicWidth = Math.Max(minWidth, productCount * 80);
            chartSalesPerProduct.Size = new Size(dynamicWidth, chartSalesPerProduct.Height);
        }

        private void PopulateExpensePieChart()
        {
            chartExpenseBreakdown.Series.Clear();
            chartExpenseBreakdown.ChartAreas[0].BackColor = Color.FromArgb(26, 29, 39);

            var series = new Series("Expense Breakdown");
            series.ChartType = SeriesChartType.Pie;
            series.IsValueShownAsLabel = true;
            series.LabelForeColor = Color.FromArgb(232, 234, 240);
            series["PieLabelStyle"] = "Outside";

            double handFee = AppData.Expenses.Where(e => e.Type == "Hand Fee").Sum(e => e.Amount);
            double cargoFee = AppData.Expenses.Where(e => e.Type == "Cargo Fee").Sum(e => e.Amount);

            if (handFee == 0 && cargoFee == 0)
            {
                series.Points.AddXY("No Data", 1);
                series.Points[0].Color = Color.FromArgb(46, 51, 71);
            }
            else
            {
                if (handFee > 0)
                {
                    series.Points.AddXY("Hand Fee", handFee);
                    series.Points[series.Points.Count - 1].Color = Color.FromArgb(245, 200, 66);
                }
                if (cargoFee > 0)
                {
                    series.Points.AddXY("Cargo Fee", cargoFee);
                    series.Points[series.Points.Count - 1].Color = Color.FromArgb(100, 180, 255);
                }
            }

            chartExpenseBreakdown.Series.Add(series);
        }

        private void RefreshExpensesGrid()
        {
            dgvExpenseList.Rows.Clear();
            foreach (var ex in AppData.Expenses.OrderByDescending(e => e.Date))
                dgvExpenseList.Rows.Add(ex.Date.ToShortDateString(), "Cycle #" + ex.MillingScheduleId, ex.Type, "₱" + ex.Amount.ToString("N2"), ex.Notes);
            lblExpenseCount.Text = "Total Expenses: ₱" + AppData.Expenses.Sum(e => e.Amount).ToString("N2");
        }

        private void RefreshActivityLog()
        {
            dgvActivityLog.Rows.Clear();
            foreach (var log in AppData.ActivityLogs.OrderByDescending(l => l.Timestamp))
                dgvActivityLog.Rows.Add(log.Timestamp.ToString("MM/dd/yyyy hh:mm:ss tt"), log.Username, log.Role, log.Action);
            lblActivityLogCount.Text = "Total Activities: " + AppData.ActivityLogs.Count;
        }

        private void RefreshAccountsGrid()
        {
            dgvAccounts.Rows.Clear();
            int rowNum = 1;
            foreach (var u in AppData.Users)
            {
                dgvAccounts.Rows.Add(rowNum++, u.Username, u.Role);
            }
            lblAccountCount.Text = "Total Accounts: " + AppData.Users.Count;
        }

        private void dgvAccounts_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var user = AppData.Users[e.RowIndex];

            if (e.ColumnIndex == dgvAccounts.Columns["AccEdit"].Index)
            {
                editingUserId = user.Id;
                lblAddAccountTitle.Text = "✏ Edit Account";
                txtAccUsername.Text = user.Username;
                txtAccPassword.Text = user.Password;
                cmbAccRole.SelectedItem = user.Role;
                if (user.Role == "Owner") cmbAccRole.Enabled = false;
                else cmbAccRole.Enabled = true;
                pnlAddAccount.Visible = true;
                pnlAddAccount.BringToFront();
            }
            else if (e.ColumnIndex == dgvAccounts.Columns["AccDelete"].Index)
            {
                if (user.Role == "Owner")
                { MessageBox.Show("Owner account cannot be deleted.", "Restricted", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }

                if (MessageBox.Show($"Delete account '{user.Username}'?", "Confirm",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                {
                    try
                    {
                        DataBaseHelper.DeleteUser(user.Id); 

                        LoadAllDataFromDb();
                        RefreshAccountsGrid();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Failed to delete account: " + ex.Message,
                            "DB Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void btnAddAccount_Click(object sender, EventArgs e)
        {
            editingUserId = -1;
            lblAddAccountTitle.Text = "+ Add Account";
            txtAccUsername.Clear();
            txtAccPassword.Clear();
            cmbAccRole.SelectedIndex = -1;
            cmbAccRole.Enabled = true;
            pnlAddAccount.Visible = true;
            pnlAddAccount.BringToFront();
        }

        private void btnSaveAccount_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtAccUsername.Text))
            { MessageBox.Show("Username is required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning); txtAccUsername.Focus(); return; }

            if (txtAccUsername.Text.Trim().Length < 3)
            { MessageBox.Show("Username must be at least 3 characters.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning); txtAccUsername.Focus(); return; }

            if (string.IsNullOrWhiteSpace(txtAccPassword.Text))
            { MessageBox.Show("Password is required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning); txtAccPassword.Focus(); return; }

            if (txtAccPassword.Text.Trim().Length < 6)
            { MessageBox.Show("Password must be at least 6 characters.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning); txtAccPassword.Focus(); return; }

            if (cmbAccRole.SelectedIndex == -1)
            { MessageBox.Show("Please select a role.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }

            string username = txtAccUsername.Text.Trim();
            string password = txtAccPassword.Text.Trim();
            string role = cmbAccRole.SelectedItem.ToString();

            try
            {
                if (editingUserId == -1)
                {
                    if (AppData.Users.Any(u => u.Username.ToLower() == username.ToLower()))
                    { MessageBox.Show("Username already exists.", "Duplicate", MessageBoxButtons.OK, MessageBoxIcon.Warning); txtAccUsername.Focus(); return; }

                    var newUser = new User { Username = username, Password = password, Role = role };

                    DataBaseHelper.AddUser(newUser);

                    MessageBox.Show("Account created successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    if (AppData.Users.Any(u => u.Username.ToLower() == username.ToLower() && u.Id != editingUserId))
                    { MessageBox.Show("Username already exists.", "Duplicate", MessageBoxButtons.OK, MessageBoxIcon.Warning); txtAccUsername.Focus(); return; }

                    var user = AppData.Users.FirstOrDefault(u => u.Id == editingUserId);
                    if (user != null)
                    {
                        user.Username = username;
                        user.Password = password;
                        if (user.Role != "Owner") user.Role = role;

                        DataBaseHelper.UpdateUser(user);
                    }
                    MessageBox.Show("Account updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                LoadAllDataFromDb();
                RefreshAccountsGrid();
                pnlAddAccount.Visible = false;
                editingUserId = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to save account: " + ex.Message,
                    "DB Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancelAccount_Click(object sender, EventArgs e)
        {
            pnlAddAccount.Visible = false;
            editingUserId = -1;
        }

        private void btnDashboard_Click(object sender, EventArgs e)
        {
            SetActivePage(btnDashboard, pnlDashboard, "Dashboard", "Overview of business performance");
            LoadAllDataFromDb();
            RefreshDashboard();
        }

        private void btnReports_Click(object sender, EventArgs e)
        {
            SetActivePage(btnReports, pnlReports, "Reports", "Sales, profit, and customer summary");
            ForceGridLayout();
            LoadAllDataFromDb();
            RefreshReports();
        }

        private void btnExpenses_Click(object sender, EventArgs e)
        {
            SetActivePage(btnExpenses, pnlExpenses, "Expenses", "Record hand-fees, cargo, and labor costs");
            ForceGridLayout();
            LoadAllDataFromDb();
            RefreshExpensesGrid();
        }

        private void btnActivityLog_Click(object sender, EventArgs e)
        {
            SetActivePage(btnActivityLog, pnlActivityLog, "Activity Log", "All system activities by staff and secretary");
            LoadAllDataFromDb();
            RefreshActivityLog();
        }

        private void btnAccountManagement_Click(object sender, EventArgs e)
        {
            SetActivePage(btnAccountManagement, pnlAccountManagement, "Account Management", "Manage system user accounts");
            LoadAllDataFromDb();
            RefreshAccountsGrid();
        }

        private void btnAddExpenseOpen_Click(object sender, EventArgs e)
        {
            txtExpenseNotes.Clear();
            txtExpenseAmount.Clear();
            cmbExpenseCycle.Items.Clear();
            for (int i = 0; i < AppData.Schedules.Count; i++)
                cmbExpenseCycle.Items.Add("Cycle #" + AppData.Schedules[i].Id + " - " + AppData.Schedules[i].Customer.Name);
            cmbExpenseCycle.SelectedIndex = -1;
            cmbExpenseType.SelectedIndex = -1;
            dtpExpenseDate.Value = DateTime.Today;
            pnlAddExpense.Visible = true;
            pnlAddExpense.BringToFront();
        }

        private void btnSaveExpense_Click(object sender, EventArgs e)
        {
            if (cmbExpenseCycle.SelectedIndex == -1)
            { MessageBox.Show("Please select a milling cycle.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }

            if (cmbExpenseType.SelectedIndex == -1)
            { MessageBox.Show("Please select an expense type.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }

            if (!double.TryParse(txtExpenseAmount.Text, out double amount) || amount <= 0)
            { MessageBox.Show("Enter a valid amount.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning); txtExpenseAmount.Focus(); return; }

            try
            {
                int cycleId = AppData.Schedules[cmbExpenseCycle.SelectedIndex].Id;

                var expense = new Expense
                {
                    Type = cmbExpenseType.SelectedItem.ToString(),
                    Amount = amount,
                    Date = dtpExpenseDate.Value,
                    Notes = txtExpenseNotes.Text.Trim(),
                    MillingScheduleId = cycleId
                };

                DataBaseHelper.AddExpense(expense);

                LoadAllDataFromDb();
                RefreshExpensesGrid();
                RefreshDashboard();
                pnlAddExpense.Visible = false;
                MessageBox.Show("Expense added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to save expense: " + ex.Message,
                    "DB Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancelExpense_Click(object sender, EventArgs e)
        {
            pnlAddExpense.Visible = false;
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            pnlLogoutConfirm.Visible = true;
            pnlLogoutConfirm.BringToFront();
        }

        private void btnLogoutYes_Click(object sender, EventArgs e) { new LoginForm().Show(); this.Close(); }
        private void btnLogoutNo_Click(object sender, EventArgs e) => pnlLogoutConfirm.Visible = false;

        private void pnlTitleBar_MouseDown(object sender, MouseEventArgs e) => dragOffset = new Point(e.X, e.Y);
        private void pnlTitleBar_MouseMove(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
                this.Location = new Point(this.Location.X + e.X - dragOffset.X, this.Location.Y + e.Y - dragOffset.Y);
        }

        private void btnClose_Click(object sender, EventArgs e) => Application.Exit();
        private void btnMinimize_Click(object sender, EventArgs e) => this.WindowState = FormWindowState.Minimized;
        private void btnMaximize_Click(object sender, EventArgs e)
        {
            this.WindowState = this.WindowState == FormWindowState.Maximized
                ? FormWindowState.Normal : FormWindowState.Maximized;
        }

        private void clockTimer_Tick(object sender, EventArgs e)
        {
            lblDateTime.Text = DateTime.Now.ToString("ddd, MMM dd yyyy  |  hh:mm:ss tt");
        }

        private void btnPrintReport_Click(object sender, EventArgs e)
        {
            PrintReport();
        }

        private void PrintReport()
        {
            double totalSales = AppData.Orders.Sum(o => o.TotalAmount);
            double totalExpenses = AppData.Expenses.Sum(ex => ex.Amount);
            double netProfit = totalSales - totalExpenses;
            int completed = AppData.Schedules.Count(s => s.Status == "Completed");
            int pending = AppData.Schedules.Count(s => s.Status == "Pending");
            double salesToday = AppData.Orders.Where(o => o.Date.Date == DateTime.Today).Sum(o => o.TotalAmount);

            string html = $@"
    <!DOCTYPE html>
    <html>
    <head>
    <meta charset='utf-8'>
    <title>RiceFlow Report</title>
    <style>
     body {{ font-family: Segoe UI, Arial, sans-serif; background: #fff; color: #222; padding: 30px; }}
        h1 {{ color: #b8860b; }}
        h2 {{ color: #444; border-bottom: 2px solid #b8860b; padding-bottom: 5px; margin-top: 30px; }}
        table {{ width: 100%; border-collapse: collapse; margin-bottom: 20px; }}
        th {{ background: #f5c842; color: #000; padding: 8px; text-align: left; }}
        td {{ padding: 7px 8px; border-bottom: 1px solid #ddd; }}
        tr:nth-child(even) {{ background: #f9f9f9; }}
        .generated {{ color: #888; font-size: 12px; margin-bottom: 20px; }}
    </style>
    </head>
    <body>
    <h1>🌾 RiceFlow - Owner Report</h1>
    <p class='generated'>Generated: {DateTime.Now:MMMM dd, yyyy hh:mm tt}</p>

    <h2>Summary</h2>
    <table>
    <tr><th>Metric</th><th>Value</th></tr>
    <tr><td>Total Sales</td><td>₱{totalSales:N2}</td></tr>
    <tr><td>Total Expenses</td><td>₱{totalExpenses:N2}</td></tr>
    <tr><td>Net Profit</td><td>₱{netProfit:N2}</td></tr>
    <tr><td>Sales Today</td><td>₱{salesToday:N2}</td></tr>
    <tr><td>Completed Schedules</td><td>{completed}</td></tr>
    <tr><td>Pending Schedules</td><td>{pending}</td></tr>
    <tr><td>Total Milling Qty (kg)</td><td>{AppData.Schedules.Sum(s => s.QuantityKg)} kg</td></tr>
    </table>

    <h2>Sales per Product</h2>
    <table>
    <tr><th>Product</th><th>Total Sales (₱)</th></tr>
    {string.Join("", AppData.Products.Select(p => $"<tr><td>{p.Name}</td><td>₱{AppData.Orders.Where(o => o.Product?.Id == p.Id).Sum(o => o.TotalAmount):N2}</td></tr>"))}
    </table>

    <h2>Expense Breakdown</h2>
    <table>
    <tr><th>Type</th><th>Amount (₱)</th></tr>
    <tr><td>Hand Fee</td><td>₱{AppData.Expenses.Where(e => e.Type == "Hand Fee").Sum(e => e.Amount):N2}</td></tr>
    <tr><td>Cargo Fee</td><td>₱{AppData.Expenses.Where(e => e.Type == "Cargo Fee").Sum(e => e.Amount):N2}</td></tr>
    </table>

    <h2>Customer Summary</h2>
    <table>
    <tr><th>Customer</th><th>Milling Type</th><th>Quantity (kg)</th><th>Date</th><th>Status</th></tr>
    {string.Join("", AppData.Schedules.OrderByDescending(s => s.ScheduleDate).Select(s => $"<tr><td>{s.Customer.Name}</td><td>{s.MillingType}</td><td>{s.QuantityKg} kg</td><td>{s.ScheduleDate.ToShortDateString()}</td><td>{s.Status}</td></tr>"))}
    </table>

    <h2>Expenses</h2>
    <table>
    <tr><th>Date</th><th>Milling Cycle</th><th>Type</th><th>Amount</th><th>Notes</th></tr>
    {string.Join("", AppData.Expenses.OrderByDescending(ex => ex.Date).Select(ex => $"<tr><td>{ex.Date.ToShortDateString()}</td><td>Cycle #{ex.MillingScheduleId}</td><td>{ex.Type}</td><td>₱{ex.Amount:N2}</td><td>{ex.Notes}</td></tr>"))}
    </table>

    </body>
    </html>";

            string path = System.IO.Path.Combine(System.IO.Path.GetTempPath(), "RiceFlow_OwnerReport.html");
            System.IO.File.WriteAllText(path, html);
            System.Diagnostics.Process.Start(path);
        }
    }
}