using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace RiceFlow_Management_System
{
    public partial class SecretaryForm : Form
    {
        private Point dragOffset;

        public SecretaryForm()
        {
            InitializeComponent();
        }

        private void SecretaryForm_Load(object sender, EventArgs e)
        {
            clockTimer.Start();
            SetupColumns();
            SetActivePage(btnDashboard, pnlDashboard, "Dashboard", "Overview of today's operations");
            RefreshDashboard();

            btnClose.Location = new Point(pnlTitleBar.Width - 32, 0);
            btnMaximize.Location = new Point(pnlTitleBar.Width - 64, 0);
            btnMinimize.Location = new Point(pnlTitleBar.Width - 96, 0);
        }

        private void SecretaryForm_Resize(object sender, EventArgs e)
        {
            btnClose.Location = new Point(pnlTitleBar.Width - 32, 0);
            btnMaximize.Location = new Point(pnlTitleBar.Width - 64, 0);
            btnMinimize.Location = new Point(pnlTitleBar.Width - 96, 0);

            pnlLogoutConfirm.Location = new Point(
                pnlSidebar.Width + (this.ClientSize.Width - pnlSidebar.Width - pnlLogoutConfirm.Width) / 2,
                (this.ClientSize.Height - pnlLogoutConfirm.Height) / 2);
        }

        private void SetActivePage(Button activeBtn, Panel activePanel, string title, string subtitle)
        {
            pnlDashboard.Visible = false;
            pnlCustomers.Visible = false;
            pnlReports.Visible = false;
            pnlCheckInventory.Visible = false;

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

        private void ForceGridLayout()
        {
            pnlCustomersGrid.Dock = DockStyle.None;
            pnlCustomersGrid.Location = new Point(0, 60);
            pnlCustomersGrid.Size = new Size(pnlCustomers.Width, pnlCustomers.Height - 60);
            dgvCustomers.Dock = DockStyle.None;
            dgvCustomers.Location = new Point(20, 10);
            dgvCustomers.Size = new Size(pnlCustomersGrid.Width - 40, pnlCustomersGrid.Height - 30);
            dgvCustomers.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;

            pnlCheckInvGrid.Dock = DockStyle.None;
            pnlCheckInvGrid.Location = new Point(0, 60);
            pnlCheckInvGrid.Size = new Size(pnlCheckInventory.Width, pnlCheckInventory.Height - 60);
            dgvCheckInventory.Dock = DockStyle.None;
            dgvCheckInventory.Location = new Point(20, 10);
            dgvCheckInventory.Size = new Size(pnlCheckInvGrid.Width - 40, pnlCheckInvGrid.Height - 30);
            dgvCheckInventory.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;

            pnlReportsGrid.Dock = DockStyle.None;
            pnlReportsGrid.Location = new Point(0, 60);
            pnlReportsGrid.Size = new Size(pnlReports.Width, pnlReports.Height - 60);
            dgvReports.Dock = DockStyle.None;
            dgvReports.Location = new Point(20, 10);
            dgvReports.Size = new Size(pnlReportsGrid.Width - 40, pnlReportsGrid.Height - 30);
            dgvReports.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        }

        private void SetupColumns()
        {
            dgvLowStock.Columns.Clear();
            dgvLowStock.Columns.Add("LSProduct", "Product");
            dgvLowStock.Columns.Add("LSStock", "Stock");
            dgvLowStock.Columns.Add("LSStatus", "Status");
            dgvLowStock.Columns["LSProduct"].Width = 160;
            dgvLowStock.Columns["LSStock"].Width = 80;
            dgvLowStock.Columns["LSStatus"].Width = 80;

            dgvRecentTrans.Columns.Clear();
            dgvRecentTrans.Columns.Add("RTCust", "Customer");
            dgvRecentTrans.Columns.Add("RTType", "Milling Type");
            dgvRecentTrans.Columns.Add("RTDate", "Date");
            dgvRecentTrans.Columns.Add("RTStatus", "Status");
            dgvRecentTrans.Columns["RTCust"].Width = 150;
            dgvRecentTrans.Columns["RTType"].Width = 100;
            dgvRecentTrans.Columns["RTDate"].Width = 90;
            dgvRecentTrans.Columns["RTStatus"].Width = 80;

            dgvCustomers.Columns.Clear();
            dgvCustomers.Columns.Add("CustId", "#");
            dgvCustomers.Columns.Add("CustName", "Customer Name");
            dgvCustomers.Columns.Add("Address", "Address");
            dgvCustomers.Columns.Add("Contact", "Contact");
            dgvCustomers.Columns.Add("Date", "Schedule Date");
            dgvCustomers.Columns.Add("Type", "Milling Type");
            dgvCustomers.Columns.Add("Qty", "Palay (kg)");
            dgvCustomers.Columns.Add("Status", "Status");

            DataGridViewButtonColumn statusBtn = new DataGridViewButtonColumn();
            statusBtn.Name = "ChangeStatus";
            statusBtn.HeaderText = "Action";
            statusBtn.Text = "Change Status";
            statusBtn.UseColumnTextForButtonValue = true;
            statusBtn.FlatStyle = FlatStyle.Flat;
            statusBtn.Width = 110;
            dgvCustomers.Columns.Add(statusBtn);

            dgvCustomers.Columns["CustId"].Width = 40;
            dgvCustomers.Columns["CustName"].Width = 140;
            dgvCustomers.Columns["Address"].Width = 120;
            dgvCustomers.Columns["Contact"].Width = 110;
            dgvCustomers.Columns["Date"].Width = 90;
            dgvCustomers.Columns["Type"].Width = 90;
            dgvCustomers.Columns["Qty"].Width = 80;
            dgvCustomers.Columns["Status"].Width = 80;
            dgvCustomers.ReadOnly = false;
            dgvCustomers.CellClick += dgvCustomers_CellClick;

            dgvReports.Columns.Clear();
            dgvReports.Columns.Add("RptLabel", "Description");
            dgvReports.Columns.Add("RptValue", "Value");
            dgvReports.Columns["RptLabel"].Width = 300;
            dgvReports.Columns["RptValue"].Width = 200;

            dgvCheckInventory.Columns.Clear();
            dgvCheckInventory.Columns.Add("InvName", "Product Name");
            dgvCheckInventory.Columns.Add("InvType", "Rice Type");
            dgvCheckInventory.Columns.Add("InvStock", "Stock (kg)");
            dgvCheckInventory.Columns.Add("InvPrice", "Price/kg (₱)");
            dgvCheckInventory.Columns.Add("InvThreshold", "Low Stock (kg)");
            dgvCheckInventory.Columns.Add("InvStatus", "Status");
            dgvCheckInventory.Columns["InvName"].Width = 180;
            dgvCheckInventory.Columns["InvType"].Width = 110;
            dgvCheckInventory.Columns["InvStock"].Width = 100;
            dgvCheckInventory.Columns["InvPrice"].Width = 100;
            dgvCheckInventory.Columns["InvThreshold"].Width = 120;
            dgvCheckInventory.Columns["InvStatus"].Width = 90;
        }

        private void RefreshDashboard()
        {
            int totalCustomers = AppData.Schedules.Count;
            int ordersToday = AppData.Schedules.Count(s => s.ScheduleDate.Date == DateTime.Today);
            double totalStock = AppData.Products.Sum(p => p.Stock);

            lblCard1Value.Text = "₱" + AppData.Orders.Sum(o => o.TotalAmount).ToString("N0");
            lblCard2Value.Text = ordersToday.ToString();
            lblCard3Value.Text = totalStock + " kg";
            lblCard4Value.Text = totalCustomers.ToString();

            dgvLowStock.Rows.Clear();
            foreach (var p in AppData.Products.Where(p => p.Stock <= p.Threshold))
                dgvLowStock.Rows.Add(p.Name, p.Stock + " kg", "⚠ Low");

            dgvRecentTrans.Rows.Clear();
            foreach (var s in AppData.Schedules.OrderByDescending(s => s.ScheduleDate).Take(5))
                dgvRecentTrans.Rows.Add(s.Customer.Name, s.MillingType, s.ScheduleDate.ToShortDateString(), s.Status);
        }

        private void RefreshCustomersGrid()
        {
            dgvCustomers.Rows.Clear();
            foreach (var s in AppData.Schedules)
                dgvCustomers.Rows.Add(s.Id, s.Customer.Name, s.Customer.Address, s.Customer.ContactNumber,
                    s.ScheduleDate.ToShortDateString(), s.MillingType, s.QuantityKg + " kg", s.Status);
            lblCustomerCount.Text = "Total Customers: " + AppData.Schedules.Count;
        }

        private void dgvCustomers_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == dgvCustomers.Columns["ChangeStatus"].Index && e.RowIndex >= 0)
            {
                var sched = AppData.Schedules[e.RowIndex];
                string next = sched.Status == "Pending" ? "Completed" : "Pending";

                if (MessageBox.Show($"Change status of {sched.Customer.Name} to '{next}'?",
                    "Update Status", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    AppData.Schedules[e.RowIndex].Status = next;
                    RefreshCustomersGrid();
                    RefreshDashboard();
                }
            }
        }

        private void RefreshReports()
        {
            dgvReports.Rows.Clear();

            int completed = AppData.Schedules.Count(s => s.Status == "Completed");
            int pending = AppData.Schedules.Count(s => s.Status == "Pending");
            double totalQty = AppData.Schedules.Sum(s => s.QuantityKg);
            double totalStock = AppData.Products.Sum(p => p.Stock);
            int lowStockCount = AppData.Products.Count(p => p.Stock <= p.Threshold);

            dgvReports.Rows.Add("Completed Schedules", completed);
            dgvReports.Rows.Add("Pending Schedules", pending);
            dgvReports.Rows.Add("Total Milling Quantity (kg)", totalQty + " kg");
            dgvReports.Rows.Add("Total Products in Inventory", AppData.Products.Count);

            foreach (var p in AppData.Products)
                dgvReports.Rows.Add($"  {p.Name} - Current Stock", p.Stock + " kg (" + (p.Stock <= p.Threshold ? "⚠ Low" : "✓ OK") + ")");

            dgvReports.Rows.Add("Total Stock (kg)", totalStock + " kg");
            dgvReports.Rows.Add("Low Stock Items", lowStockCount);

            var types = AppData.Schedules.GroupBy(s => s.MillingType);
            foreach (var t in types)
                dgvReports.Rows.Add($"  {t.Key} - Schedule Count", t.Count());
        }

        private void RefreshCheckInventory()
        {
            dgvCheckInventory.Rows.Clear();
            foreach (var p in AppData.Products)
            {
                string status = p.Stock <= p.Threshold ? "⚠ Low" : "✓ OK";
                dgvCheckInventory.Rows.Add(p.Name, p.RiceType, p.Stock + " kg", "₱" + p.Price, p.Threshold + " kg", status);
            }
            lblInventoryCount.Text = "Total Products: " + AppData.Products.Count;
        }

        private void btnDashboard_Click(object sender, EventArgs e)
        {
            SetActivePage(btnDashboard, pnlDashboard, "Dashboard", "Overview of today's operations");
            RefreshDashboard();
        }

        private void btnCustomers_Click(object sender, EventArgs e)
        {
            SetActivePage(btnCustomers, pnlCustomers, "Customers", "View and manage milling schedule customers");
            ForceGridLayout();
            RefreshCustomersGrid();
        }

        private void btnReports_Click(object sender, EventArgs e)
        {
            SetActivePage(btnReports, pnlReports, "Reports", "Sales and customer summary reports");
            ForceGridLayout();
            RefreshReports();
        }

        private void btnCheckInventory_Click(object sender, EventArgs e)
        {
            SetActivePage(btnCheckInventory, pnlCheckInventory, "Check Inventory", "View current stock levels");
            ForceGridLayout();
            RefreshCheckInventory();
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