using System;
using System.Data.SqlTypes;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace RiceFlow_Management_System
{
    public partial class OwnerForm : Form
    {
        private Point dragOffset;

        public OwnerForm()
        {
            InitializeComponent();
        }

        private void OwnerForm_Load(object sender, EventArgs e)
        {
            clockTimer.Start();
            SetupColumns();
            SetActivePage(btnDashboard, pnlDashboard, "Dashboard", "Overview of business performance");
            RefreshDashboard();

            btnClose.Location = new Point(pnlTitleBar.Width - 32, 0);
            btnMaximize.Location = new Point(pnlTitleBar.Width - 64, 0);
            btnMinimize.Location = new Point(pnlTitleBar.Width - 96, 0);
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
        }

        private void SetActivePage(Button activeBtn, Panel activePanel, string title, string subtitle)
        {
            pnlDashboard.Visible = false;
            pnlReports.Visible = false;
            pnlExpenses.Visible = false;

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

            dgvSalesSummary.Columns.Clear();
            dgvSalesSummary.Columns.Add("SSDesc", "Description");
            dgvSalesSummary.Columns.Add("SSValue", "Value");
            dgvSalesSummary.Columns["SSDesc"].Width = 300;
            dgvSalesSummary.Columns["SSValue"].Width = 200;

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

            dgvProfitReport.Columns.Clear();
            dgvProfitReport.Columns.Add("PRDesc", "Metric");
            dgvProfitReport.Columns.Add("PRValue", "Value");
            dgvProfitReport.Columns["PRDesc"].Width = 300;
            dgvProfitReport.Columns["PRValue"].Width = 200;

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
            double totalSales = AppData.Orders.Sum(o => o.TotalAmount);
            double totalExpenses = AppData.Expenses.Sum(ex => ex.Amount);
            double netProfit = totalSales - totalExpenses;
            int completed = AppData.Schedules.Count(s => s.Status == "Completed");
            int pending = AppData.Schedules.Count(s => s.Status == "Pending");

            dgvProfitReport.Rows.Clear();
            dgvProfitReport.Rows.Add("Total Sales", "₱" + totalSales.ToString("N2"));
            dgvProfitReport.Rows.Add("Total Expenses", "₱" + totalExpenses.ToString("N2"));
            dgvProfitReport.Rows.Add("Net Profit", "₱" + netProfit.ToString("N2"));
            dgvProfitReport.Rows.Add("Completed Schedules", completed);
            dgvProfitReport.Rows.Add("Pending Schedules", pending);
            dgvProfitReport.Rows.Add("Total Milling Qty (kg)", AppData.Schedules.Sum(s => s.QuantityKg) + " kg");

            var types = AppData.Schedules.GroupBy(s => s.MillingType);
            foreach (var t in types)
                dgvProfitReport.Rows.Add($"  {t.Key} - Schedule Count", t.Count());

            dgvSalesSummary.Rows.Clear();
            dgvSalesSummary.Rows.Add("Total Orders", AppData.Orders.Count);
            dgvSalesSummary.Rows.Add("Total Revenue", "₱" + totalSales.ToString("N2"));
            dgvSalesSummary.Rows.Add("Sales Today", "₱" + AppData.Orders.Where(o => o.Date.Date == DateTime.Today).Sum(o => o.TotalAmount).ToString("N2"));
            foreach (var o in AppData.Orders.OrderByDescending(o => o.Date).Take(10))
                dgvSalesSummary.Rows.Add($"  {o.Customer.Name} ({o.Date.ToShortDateString()})", "₱" + o.TotalAmount.ToString("N2"));

            dgvCustomerSummary.Rows.Clear();
            foreach (var s in AppData.Schedules.OrderByDescending(s => s.ScheduleDate))
                dgvCustomerSummary.Rows.Add(s.Customer.Name, s.MillingType, s.QuantityKg + " kg", s.ScheduleDate.ToShortDateString(), s.Status);
        }

        private void RefreshExpensesGrid()
        {
            dgvExpenseList.Rows.Clear();
            foreach (var ex in AppData.Expenses.OrderByDescending(e => e.Date))
                dgvExpenseList.Rows.Add(ex.Date.ToShortDateString(), "Cycle #" + ex.MillingScheduleId, ex.Type, "₱" + ex.Amount.ToString("N2"), ex.Notes);
            lblExpenseCount.Text = "Total Expenses: ₱" + AppData.Expenses.Sum(e => e.Amount).ToString("N2");
        }

        private void btnDashboard_Click(object sender, EventArgs e)
        {
            SetActivePage(btnDashboard, pnlDashboard, "Dashboard", "Overview of business performance");
            RefreshDashboard();
        }

        private void btnReports_Click(object sender, EventArgs e)
        {
            SetActivePage(btnReports, pnlReports, "Reports", "Sales, profit, and customer summary");
            ForceGridLayout();
            RefreshReports();
        }

        private void btnExpenses_Click(object sender, EventArgs e)
        {
            SetActivePage(btnExpenses, pnlExpenses, "Expenses", "Record hand-fees, cargo, and labor costs");
            ForceGridLayout();
            RefreshExpensesGrid();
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

            int cycleId = AppData.Schedules[cmbExpenseCycle.SelectedIndex].Id;

            AppData.Expenses.Add(new Expense
            {
                Id = AppData.NextExpenseId++,
                Type = cmbExpenseType.SelectedItem.ToString(),
                Amount = amount,
                Date = dtpExpenseDate.Value,
                Notes = txtExpenseNotes.Text.Trim(),
                MillingScheduleId = cycleId
            });

            RefreshExpensesGrid();
            RefreshDashboard();
            pnlAddExpense.Visible = false;
            MessageBox.Show("Expense added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
    }
}