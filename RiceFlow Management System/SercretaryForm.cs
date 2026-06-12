using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Printing;
using System.Linq;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace RiceFlow_Management_System
{
    public partial class SecretaryForm : Form
    {
        private Point dragOffset;
        private PrintDocument _printDoc;
        private List<string> _printLines;

        private List<CartItem> _cart = new List<CartItem>();
        private string _currentBuyer = "";

        private string _reportPeriod = "Daily";

        // Placeholder color constant
        private static readonly Color PlaceholderColor = Color.FromArgb(80, 90, 120);
        private static readonly Color NormalTextColor = Color.FromArgb(232, 234, 240);

        public SecretaryForm()
        {
            InitializeComponent();
        }

        private void SecretaryForm_Load(object sender, EventArgs e)
        {
            clockTimer.Start();
            SetupColumns();
            SetActivePage(btnDashboard, pnlDashboard, "Dashboard", "Overview of today's operations");
            LoadAllDataFromDb();
            RefreshDashboard();

            lblUsername.Text = AppData.CurrentUsername;
            lblRole.Text = AppData.CurrentRole;

            btnClose.Location = new Point(pnlTitleBar.Width - 32, 0);
            btnMaximize.Location = new Point(pnlTitleBar.Width - 64, 0);
            btnMinimize.Location = new Point(pnlTitleBar.Width - 96, 0);

            SetPlaceholder(txtPOSSearch, "🔍  Search buyer / product...");
            SetPlaceholder(txtCustomerSearch, "🔍  Search customers...");
            SetPlaceholder(txtInventorySearch, "🔍  Search products...");
            SetPlaceholder(txtTransactionSearch, "🔍  Search transactions...");

            lblUsername.Text = AppData.CurrentFullName;
            lblRole.Text = AppData.CurrentRole;
        }

        private void SetPlaceholder(TextBox txt, string placeholder)
        {
            txt.Text = placeholder;
            txt.ForeColor = PlaceholderColor;
            txt.GotFocus += (s, e) =>
            {
                if (txt.Text == placeholder)
                {
                    txt.Text = "";
                    txt.ForeColor = NormalTextColor;
                }
            };
            txt.LostFocus += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(txt.Text))
                {
                    txt.Text = placeholder;
                    txt.ForeColor = PlaceholderColor;
                }
            };
        }

        private bool IsPlaceholder(TextBox txt)
        {
            return txt.ForeColor == PlaceholderColor;
        }

        private void LoadAllDataFromDb()
        {
            try
            {
                AppData.Products = DataBaseHelper.GetProducts();
                AppData.Schedules = DataBaseHelper.GetMillingSchedules();
                AppData.Orders = DataBaseHelper.GetOrders();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to load data: " + ex.Message,
                    "DB Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SecretaryForm_Resize(object sender, EventArgs e)
        {
            btnClose.Location = new Point(pnlTitleBar.Width - 32, 0);
            btnMaximize.Location = new Point(pnlTitleBar.Width - 64, 0);
            btnMinimize.Location = new Point(pnlTitleBar.Width - 96, 0);

            int contentWidth = pnlDashboard.Width - 48;
            int cardWidth = (contentWidth - 30) / 4;
            pnlCard1.Size = pnlCard2.Size = pnlCard3.Size = pnlCard4.Size = new Size(cardWidth, 100);
            pnlCard1.Location = new Point(24, 20);
            pnlCard2.Location = new Point(24 + cardWidth + 10, 20);
            pnlCard3.Location = new Point(24 + (cardWidth + 10) * 2, 20);
            pnlCard4.Location = new Point(24 + (cardWidth + 10) * 3, 20);

            pnlLogoutConfirm.Location = new Point(
                pnlSidebar.Width + (ClientSize.Width - pnlSidebar.Width - pnlLogoutConfirm.Width) / 2,
                (ClientSize.Height - pnlLogoutConfirm.Height) / 2);

            pnlAddSale.Location = new Point(
                pnlSidebar.Width + (ClientSize.Width - pnlSidebar.Width - pnlAddSale.Width) / 2,
                pnlTitleBar.Height + pnlTopBar.Height +
                    (ClientSize.Height - pnlTitleBar.Height - pnlTopBar.Height - pnlAddSale.Height) / 2);

            ResizeReportsLayout();
        }

        private void ResizeReportsLayout()
        {
            if (pnlReportsGrid == null || dgvReports == null || pnlSalesBarChart == null) return;
            int w = pnlReportsGrid.Width - 40;
            dgvReports.Size = new Size(w, 220);
            dgvReports.Location = new Point(20, 10);
            pnlSalesBarChart.Size = new Size(w, 270);
            pnlSalesBarChart.Location = new Point(20, 245);
            pnlSalesBarChartScroll.Size = new Size(w - 10, 232);
            int dynW = Math.Max(pnlSalesBarChartScroll.Width - 5,
                                Math.Max(1, AppData.Products.Count) * 80);
            chartSalesPerProduct.Size = new Size(dynW, 228);
        }

        private void SetActivePage(Button activeBtn, Panel activePanel, string title, string subtitle)
        {
            pnlDashboard.Visible = false;
            pnlCustomers.Visible = false;
            pnlReports.Visible = false;
            pnlCheckInventory.Visible = false;
            pnlPOS.Visible = false;
            pnlTransactionLogs.Visible = false;

            foreach (Control ctrl in pnlSidebar.Controls)
                if (ctrl is Button btn)
                {
                    btn.BackColor = Color.FromArgb(26, 29, 39);
                    btn.ForeColor = Color.FromArgb(138, 143, 168);
                }

            activeBtn.BackColor = Color.FromArgb(38, 42, 60);
            activeBtn.ForeColor = Color.FromArgb(245, 200, 66);
            activePanel.Visible = true;
            lblPageTitle.Text = title;
            lblPageSubtitle.Text = subtitle;
        }

        private void ForceGridLayout()
        {
            void Fix(Panel grid, Panel parent, DataGridView dgv)
            {
                grid.Dock = DockStyle.None;
                grid.Location = new Point(0, 60);
                grid.Size = new Size(parent.Width, parent.Height - 60);
                dgv.Dock = DockStyle.None;
                dgv.Location = new Point(20, 10);
                dgv.Size = new Size(grid.Width - 40, grid.Height - 30);
                dgv.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            }
            Fix(pnlCustomersGrid, pnlCustomers, dgvCustomers);
            Fix(pnlCheckInvGrid, pnlCheckInventory, dgvCheckInventory);
            Fix(pnlPOSGrid, pnlPOS, dgvSalesHistory);
            pnlReportsGrid.Dock = DockStyle.None;
            pnlReportsGrid.Location = new Point(0, 60);
            pnlReportsGrid.Size = new Size(pnlReports.Width, pnlReports.Height - 60);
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
            dgvCustomers.Columns.Add("Delivery", "Delivery Date");
            dgvCustomers.Columns.Add("Type", "Milling Type");
            dgvCustomers.Columns.Add("Qty", "Palay (kg)");
            dgvCustomers.Columns.Add("Status", "Status");
            var statusBtn = new DataGridViewButtonColumn
            {
                Name = "ChangeStatus",
                HeaderText = "Action",
                Text = "Change Status",
                UseColumnTextForButtonValue = true,
                FlatStyle = FlatStyle.Flat,
                Width = 110
            };
            dgvCustomers.Columns.Add(statusBtn);
            dgvCustomers.Columns["CustId"].Width = 40;
            dgvCustomers.Columns["CustName"].Width = 130;
            dgvCustomers.Columns["Address"].Width = 110;
            dgvCustomers.Columns["Contact"].Width = 100;
            dgvCustomers.Columns["Date"].Width = 90;
            dgvCustomers.Columns["Delivery"].Width = 90;
            dgvCustomers.Columns["Type"].Width = 80;
            dgvCustomers.Columns["Qty"].Width = 70;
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
            dgvCheckInventory.Columns.Add("InvInitPrice", "Initial Price");
            dgvCheckInventory.Columns.Add("InvThreshold", "Low Stock (kg)");
            dgvCheckInventory.Columns.Add("InvStatus", "Status");
            dgvCheckInventory.Columns["InvName"].Width = 160;
            dgvCheckInventory.Columns["InvType"].Width = 100;
            dgvCheckInventory.Columns["InvStock"].Width = 90;
            dgvCheckInventory.Columns["InvPrice"].Width = 90;
            dgvCheckInventory.Columns["InvInitPrice"].Width = 100;
            dgvCheckInventory.Columns["InvThreshold"].Width = 110;
            dgvCheckInventory.Columns["InvStatus"].Width = 80;

            dgvSalesHistory.Columns.Clear();
            dgvSalesHistory.Columns.Add("SHDate", "Date");
            dgvSalesHistory.Columns.Add("SHBuyer", "Buyer Name");
            dgvSalesHistory.Columns.Add("SHProduct", "Product");
            dgvSalesHistory.Columns.Add("SHQty", "Qty (kg)");
            dgvSalesHistory.Columns.Add("SHPrice", "Price/kg (₱)");
            dgvSalesHistory.Columns.Add("SHTotal", "Total (₱)");
            dgvSalesHistory.Columns["SHDate"].Width = 100;
            dgvSalesHistory.Columns["SHBuyer"].Width = 150;
            dgvSalesHistory.Columns["SHProduct"].Width = 150;
            dgvSalesHistory.Columns["SHQty"].Width = 80;
            dgvSalesHistory.Columns["SHPrice"].Width = 90;
            dgvSalesHistory.Columns["SHTotal"].Width = 100;

            dgvCart.Columns.Clear();
            dgvCart.Columns.Add("CartProduct", "Product");
            dgvCart.Columns.Add("CartQty", "Qty (kg)");
            dgvCart.Columns.Add("CartPrice", "Price/kg (₱)");
            dgvCart.Columns.Add("CartTotal", "Total (₱)");
            var removeBtn = new DataGridViewButtonColumn
            {
                Name = "CartRemove",
                HeaderText = "",
                Text = "✕",
                UseColumnTextForButtonValue = true,
                FlatStyle = FlatStyle.Flat,
                Width = 40
            };
            dgvCart.Columns.Add(removeBtn);
            dgvCart.Columns["CartProduct"].Width = 160;
            dgvCart.Columns["CartQty"].Width = 80;
            dgvCart.Columns["CartPrice"].Width = 90;
            dgvCart.Columns["CartTotal"].Width = 90;
            dgvCart.ReadOnly = false;
            dgvCart.CellClick += DgvCart_CellClick;

            dgvTransactionLogs.Columns.Clear();
            dgvTransactionLogs.Columns.Add("TLId", "#");
            dgvTransactionLogs.Columns.Add("TLDate", "Date");
            dgvTransactionLogs.Columns.Add("TLBuyer", "Buyer");
            dgvTransactionLogs.Columns.Add("TLProduct", "Product");
            dgvTransactionLogs.Columns.Add("TLQty", "Qty (kg)");
            dgvTransactionLogs.Columns.Add("TLPrice", "Price/kg (₱)");
            dgvTransactionLogs.Columns.Add("TLTotal", "Total (₱)");
            dgvTransactionLogs.Columns.Add("TLStatus", "Status");
            dgvTransactionLogs.Columns["TLId"].Width = 40;
            dgvTransactionLogs.Columns["TLDate"].Width = 130;
            dgvTransactionLogs.Columns["TLBuyer"].Width = 140;
            dgvTransactionLogs.Columns["TLProduct"].Width = 140;
            dgvTransactionLogs.Columns["TLQty"].Width = 80;
            dgvTransactionLogs.Columns["TLPrice"].Width = 90;
            dgvTransactionLogs.Columns["TLTotal"].Width = 100;
            dgvTransactionLogs.Columns["TLStatus"].Width = 90;
        }

        private void RefreshDashboard()
        {
            int ordersToday = AppData.Orders.Count(o => o.Date.Date == DateTime.Today);
            double totalStock = AppData.Products.Sum(p => p.Stock);
            double salesToday = AppData.Orders
                .Where(o => o.Date.Date == DateTime.Today).Sum(o => o.TotalAmount);

            lblCard1Value.Text = "₱" + salesToday.ToString("N0");
            lblCard2Value.Text = ordersToday.ToString();
            lblCard3Value.Text = totalStock + " kg";
            lblCard4Value.Text = AppData.Schedules.Count.ToString();

            dgvLowStock.Rows.Clear();
            foreach (var p in AppData.Products.Where(p => p.Stock <= p.Threshold))
                dgvLowStock.Rows.Add(p.Name, p.Stock + " kg", "Low");

            dgvRecentTrans.Rows.Clear();
            foreach (var s in AppData.Schedules.OrderByDescending(s => s.ScheduleDate).Take(5))
                dgvRecentTrans.Rows.Add(s.Customer.Name, s.MillingType,
                    s.ScheduleDate.ToShortDateString(), s.Status);
        }

        private void RefreshCustomersGrid(string search = "")
        {
            dgvCustomers.Rows.Clear();
            var data = AppData.Schedules.AsEnumerable();
            if (!string.IsNullOrWhiteSpace(search))
            {
                string s = search.ToLower();
                data = data.Where(x =>
                    x.Customer.Name.ToLower().Contains(s) ||
                    x.Customer.ContactNumber.ToLower().Contains(s) ||
                    x.Status.ToLower().Contains(s) ||
                    x.MillingType.ToLower().Contains(s));
            }
            int row = 1;
            foreach (var s in data)
                dgvCustomers.Rows.Add(row++, s.Customer.Name, s.Customer.Address,
                    s.Customer.ContactNumber,
                    s.ScheduleDate.ToShortDateString(),
                    s.DeliveryDate.ToShortDateString(),
                    s.MillingType, s.QuantityKg + " kg", s.Status);
            lblCustomerCount.Text = "Total Customers: " + AppData.Schedules.Count;
        }

        private void dgvCustomers_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex != dgvCustomers.Columns["ChangeStatus"].Index || e.RowIndex < 0) return;

            string searchTerm = IsPlaceholder(txtCustomerSearch) ? "" : txtCustomerSearch.Text;
            var filtered = AppData.Schedules.AsEnumerable();
            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                string s2 = searchTerm.ToLower();
                filtered = filtered.Where(x =>
                    x.Customer.Name.ToLower().Contains(s2) ||
                    x.Customer.ContactNumber.ToLower().Contains(s2) ||
                    x.Status.ToLower().Contains(s2) ||
                    x.MillingType.ToLower().Contains(s2));
            }
            var list = filtered.ToList();
            if (e.RowIndex >= list.Count) return;
            var sched = list[e.RowIndex];

            string next = sched.Status == "Pending" ? "On-going" :
                          sched.Status == "On-going" ? "Completed" : "Pending";

            if (MessageBox.Show($"Change status of {sched.Customer.Name} to '{next}'?",
                "Update Status", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    sched.Status = next;
                    DataBaseHelper.UpdateMillingSchedule(sched);
                    DataBaseHelper.LogActivity(AppData.CurrentUserId,
                        $"Updated customer {sched.Customer.Name} status to {next}", "Update Schedule");
                    LoadAllDataFromDb();
                    RefreshCustomersGrid(IsPlaceholder(txtCustomerSearch) ? "" : txtCustomerSearch.Text);
                    RefreshDashboard();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Failed to update status: " + ex.Message,
                        "DB Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void txtCustomerSearch_TextChanged(object sender, EventArgs e)
        {
            if (IsPlaceholder(txtCustomerSearch)) return;
            RefreshCustomersGrid(txtCustomerSearch.Text);
        }

        private (DateTime from, DateTime to) GetReportRange()
        {
            DateTime today = DateTime.Today;
            switch (_reportPeriod)
            {
                case "Weekly":
                    int diff = (int)today.DayOfWeek;
                    return (today.AddDays(-diff), today.AddDays(7 - diff - 1));
                case "Monthly":
                    return (new DateTime(today.Year, today.Month, 1),
                            new DateTime(today.Year, today.Month,
                                DateTime.DaysInMonth(today.Year, today.Month)));
                case "Yearly":
                    return (new DateTime(today.Year, 1, 1), new DateTime(today.Year, 12, 31));
                default: // Daily
                    return (today, today);
            }
        }

        private void RefreshReports()
        {
            var (from, to) = GetReportRange();
            var orders = DataBaseHelper.GetOrders(from, to);
            var expenses = DataBaseHelper.GetExpenses(from, to);

            dgvReports.Rows.Clear();

            int completed = AppData.Schedules.Count(s => s.Status == "Completed");
            int pending = AppData.Schedules.Count(s => s.Status == "Pending");
            int ongoing = AppData.Schedules.Count(s => s.Status == "On-going");
            double totalQty = AppData.Schedules.Sum(s => s.QuantityKg);
            double totalStock = AppData.Products.Sum(p => p.Stock);
            double totalSales = orders.Sum(o => o.TotalAmount);
            double totalExp = expenses.Sum(e => e.Amount);

            dgvReports.Rows.Add($"Period", $"{_reportPeriod}  ({from:MM/dd/yyyy} – {to:MM/dd/yyyy})");
            dgvReports.Rows.Add("Sales (period)", "₱" + totalSales.ToString("N2"));
            dgvReports.Rows.Add("Expenses (period)", "₱" + totalExp.ToString("N2"));
            dgvReports.Rows.Add("Net (period)", "₱" + (totalSales - totalExp).ToString("N2"));
            dgvReports.Rows.Add("Total Orders", orders.Count);
            dgvReports.Rows.Add("Completed Schedules", completed);
            dgvReports.Rows.Add("On-going Schedules", ongoing);
            dgvReports.Rows.Add("Pending Schedules", pending);
            dgvReports.Rows.Add("Total Milling Qty", totalQty + " kg");
            dgvReports.Rows.Add("Total Stock", totalStock + " kg");
            dgvReports.Rows.Add("Low Stock Items", AppData.Products.Count(p => p.Stock <= p.Threshold));

            foreach (var p in AppData.Products)
            {
                double ps = orders.Where(o => o.Product?.Id == p.Id).Sum(o => o.TotalAmount);
                dgvReports.Rows.Add($"  {p.Name} — Sales", "₱" + ps.ToString("N2") +
                    $"  (stock: {p.Stock} kg — " + (p.Stock <= p.Threshold ? "Low" : "OK") + ")");
            }

            ResizeReportsLayout();
            PopulateSalesBarChart(orders);
        }

        private void cmbReportPeriod_SelectedIndexChanged(object sender, EventArgs e)
        {
            _reportPeriod = cmbReportPeriod.SelectedItem?.ToString() ?? "Daily";
            RefreshReports();
        }

        private void PopulateSalesBarChart(List<Order> orders = null)
        {
            if (orders == null) orders = AppData.Orders;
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

            var series = new Series("Sales per Product")
            {
                ChartType = SeriesChartType.Column,
                Color = Color.FromArgb(245, 200, 66),
                IsValueShownAsLabel = true,
                LabelForeColor = Color.FromArgb(232, 234, 240)
            };
            series["PointWidth"] = "0.6";

            foreach (var p in AppData.Products)
                series.Points.AddXY(p.Name,
                    orders.Where(o => o.Product?.Id == p.Id).Sum(o => o.TotalAmount));

            if (series.Points.Count == 0) series.Points.AddXY("No Data", 0);
            chartSalesPerProduct.Series.Add(series);

            int dynW = Math.Max(pnlSalesBarChartScroll.Width - 5,
                                Math.Max(1, AppData.Products.Count) * 80);
            chartSalesPerProduct.Size = new Size(dynW, chartSalesPerProduct.Height);
        }

        private void RefreshCheckInventory(string search = "")
        {
            dgvCheckInventory.Rows.Clear();
            var data = AppData.Products.AsEnumerable();
            if (!string.IsNullOrWhiteSpace(search))
            {
                string s = search.ToLower();
                data = data.Where(p =>
                    p.Name.ToLower().Contains(s) ||
                    p.RiceType.ToLower().Contains(s));
            }
            foreach (var p in data)
            {
                string status = p.Stock <= p.Threshold ? "Low" : "OK";
                dgvCheckInventory.Rows.Add(p.Name, p.RiceType,
                    p.Stock + " kg", "₱" + p.Price,
                    "₱" + p.InitialPrice,
                    p.Threshold + " kg", status);
            }
            lblInventoryCount.Text = "Total Products: " + AppData.Products.Count;
        }

        private void txtInventorySearch_TextChanged(object sender, EventArgs e)
        {
            if (IsPlaceholder(txtInventorySearch)) return;
            RefreshCheckInventory(txtInventorySearch.Text);
        }

        private void RefreshPOS(string search = "")
        {
            cmbSaleProduct.Items.Clear();
            foreach (var p in AppData.Products)
                cmbSaleProduct.Items.Add(p.Name);

            double salesToday = AppData.Orders
                .Where(o => o.Date.Date == DateTime.Today).Sum(o => o.TotalAmount);
            lblSalesToday.Text = "Sales Today: ₱" + salesToday.ToString("N2");

            var data = AppData.Orders.AsEnumerable();
            if (!string.IsNullOrWhiteSpace(search))
            {
                string s = search.ToLower();
                data = data.Where(o =>
                    o.Customer.Name.ToLower().Contains(s) ||
                    (o.Product?.Name ?? "").ToLower().Contains(s));
            }

            dgvSalesHistory.Rows.Clear();
            foreach (var o in data.OrderByDescending(o => o.Date))
                dgvSalesHistory.Rows.Add(
                    o.Date.ToString("MM/dd/yyyy hh:mm tt"),
                    o.Customer.Name,
                    o.Product?.Name ?? "-",
                    o.QuantityKg + " kg",
                    "₱" + (o.Product?.Price ?? 0).ToString("N2"),
                    "₱" + o.TotalAmount.ToString("N2"));

            lblSalesCount.Text = "Total Sales: " + AppData.Orders.Count;
        }

        private void txtPOSSearch_TextChanged(object sender, EventArgs e)
        {
            if (IsPlaceholder(txtPOSSearch)) return;
            RefreshPOS(txtPOSSearch.Text);
        }

        private void RefreshCart()
        {
            dgvCart.Rows.Clear();
            foreach (var item in _cart)
                dgvCart.Rows.Add(item.Product.Name,
                    item.QuantityKg + " kg",
                    "₱" + item.Price.ToString("N2"),
                    "₱" + item.Total.ToString("N2"));

            double cartTotal = _cart.Sum(i => i.Total);
            lblCartTotal.Text = "Cart Total: ₱" + cartTotal.ToString("N2");
        }

        private void DgvCart_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == dgvCart.Columns["CartRemove"].Index && e.RowIndex >= 0)
            {
                _cart.RemoveAt(e.RowIndex);
                RefreshCart();
            }
        }

        private void btnAddToCart_Click(object sender, EventArgs e)
        {
            if (cmbSaleProduct.SelectedIndex == -1)
            { MessageBox.Show("Select a product.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }

            if (!double.TryParse(txtSaleQty.Text, out double qty) || qty <= 0)
            { MessageBox.Show("Enter a valid quantity.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning); txtSaleQty.Focus(); return; }

            var product = AppData.Products[cmbSaleProduct.SelectedIndex];

            double inCart = _cart.Where(i => i.Product.Id == product.Id).Sum(i => i.QuantityKg);
            double available = product.Stock - inCart;
            if (qty > available)
            { MessageBox.Show($"Insufficient stock. Available: {available:N2} kg.", "Stock Error", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }

            var existing = _cart.FirstOrDefault(i => i.Product.Id == product.Id);
            if (existing != null)
                existing.QuantityKg += qty;
            else
                _cart.Add(new CartItem { Product = product, QuantityKg = qty, Price = product.Price });

            cmbSaleProduct.SelectedIndex = -1;
            txtSaleQty.Clear();
            txtSalePrice.Clear();
            lblAvailableStock.Text = "Available: -";
            RefreshCart();
        }

        private void btnConfirmSale_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtSaleBuyer.Text))
            { MessageBox.Show("Buyer name is required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning); txtSaleBuyer.Focus(); return; }

            if (_cart.Count == 0)
            { MessageBox.Show("Cart is empty. Add at least one item.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }

            string sessionId = Guid.NewGuid().ToString("N").Substring(0, 12).ToUpper();

            // capture total before clearing cart
            double grandTotal = _cart.Sum(i => i.Total);

            try
            {
                var cust = new Customer
                {
                    Name = txtSaleBuyer.Text.Trim(),
                    Address = "-",
                    ContactNumber = "-"
                };
                DataBaseHelper.AddCustomer(cust);

                foreach (var item in _cart)
                {
                    var order = new Order
                    {
                        Customer = cust,
                        Product = item.Product,
                        QuantityKg = item.QuantityKg,
                        TotalAmount = item.Total,
                        Date = DateTime.Now,
                        Status = "Completed",
                        SessionId = sessionId
                    };
                    DataBaseHelper.AddOrder(order);

                    item.Product.Stock -= item.QuantityKg;
                    DataBaseHelper.UpdateProduct(item.Product);

                    DataBaseHelper.LogTransaction(order.Id, cust.Id, item.Product.Id,
                        AppData.CurrentUserId, "Sale",
                        item.QuantityKg, item.Price, item.Total,
                        "Completed", sessionId);
                }

                DataBaseHelper.LogActivity(AppData.CurrentUserId,
                    $"POS Sale #{sessionId} — {_cart.Count} items — " +
                    $"₱{grandTotal:N2} — Buyer: {cust.Name}", "POS Sale");

                // Reset
                _cart.Clear();
                txtSaleBuyer.Clear();
                RefreshCart();
                pnlAddSale.Visible = false;

                LoadAllDataFromDb();
                RefreshPOS();
                RefreshDashboard();

                MessageBox.Show($"Sale #{sessionId} recorded successfully!\nTotal: ₱{grandTotal:N2}",
                    "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to save sale: " + ex.Message,
                    "DB Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancelSale_Click(object sender, EventArgs e)
        {
            _cart.Clear();
            RefreshCart();
            txtSaleBuyer.Clear();
            pnlAddSale.Visible = false;
        }

        private void btnNewSale_Click(object sender, EventArgs e)
        {
            _cart.Clear();
            RefreshCart();
            txtSaleBuyer.Clear();
            cmbSaleProduct.SelectedIndex = -1;
            txtSaleQty.Clear();
            txtSalePrice.Clear();
            lblAvailableStock.Text = "Available: -";
            pnlAddSale.Visible = true;
            pnlAddSale.BringToFront();
        }

        private void cmbSaleProduct_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbSaleProduct.SelectedIndex >= 0)
            {
                var product = AppData.Products[cmbSaleProduct.SelectedIndex];
                double inCart = _cart.Where(i => i.Product.Id == product.Id).Sum(i => i.QuantityKg);
                txtSalePrice.Text = product.Price.ToString("N2");
                lblAvailableStock.Text = "Available: " + (product.Stock - inCart) + " kg";
            }
        }

        private void txtSaleQty_TextChanged(object sender, EventArgs e)
        {
            if (double.TryParse(txtSaleQty.Text, out double qty) && cmbSaleProduct.SelectedIndex >= 0)
                lblSaleTotal.Text = "Item Total: ₱" + (qty * AppData.Products[cmbSaleProduct.SelectedIndex].Price).ToString("N2");
            else
                lblSaleTotal.Text = "Item Total: ₱0.00";
        }

        private void RefreshTransactionLogs(string search = "")
        {
            try
            {
                var logs = DataBaseHelper.GetTransactionLogs();
                if (!string.IsNullOrWhiteSpace(search))
                {
                    string s = search.ToLower();
                    logs = logs.Where(t =>
                        t.CustomerName.ToLower().Contains(s) ||
                        t.ProductName.ToLower().Contains(s) ||
                        t.Username.ToLower().Contains(s) ||
                        t.SessionId.ToLower().Contains(s)).ToList();
                }
                dgvTransactionLogs.Rows.Clear();
                int rowNum = 1;
                foreach (var tl in logs)
                    dgvTransactionLogs.Rows.Add(rowNum++,
                        tl.Date.ToString("MM/dd/yyyy hh:mm tt"),
                        tl.CustomerName, tl.ProductName,
                        tl.QuantityKg + " kg",
                        "₱" + tl.PricePerKg.ToString("N2"),
                        "₱" + tl.TotalAmount.ToString("N2"),
                        tl.Status);
                lblTransactionCount.Text = "Total Transactions: " + logs.Count;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to load transaction logs: " + ex.Message,
                    "DB Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void txtTransactionSearch_TextChanged(object sender, EventArgs e)
        {
            if (IsPlaceholder(txtTransactionSearch)) return;
            RefreshTransactionLogs(txtTransactionSearch.Text);
        }

        private void btnDashboard_Click(object sender, EventArgs e)
        {
            SetActivePage(btnDashboard, pnlDashboard, "Dashboard", "Overview of today's operations");
            LoadAllDataFromDb(); RefreshDashboard();
        }

        private void btnPOS_Click(object sender, EventArgs e)
        {
            SetActivePage(btnPOS, pnlPOS, "🛒 POS / Sales", "Record rice sales and update inventory");
            ForceGridLayout(); LoadAllDataFromDb(); RefreshPOS();
        }

        private void btnCustomers_Click(object sender, EventArgs e)
        {
            SetActivePage(btnCustomers, pnlCustomers, "Customers",
                "View and manage milling schedule customers");
            ForceGridLayout(); LoadAllDataFromDb(); RefreshCustomersGrid();
        }

        private void btnReports_Click(object sender, EventArgs e)
        {
            SetActivePage(btnReports, pnlReports, "Reports", "Sales and customer summary reports");
            ForceGridLayout(); LoadAllDataFromDb(); RefreshReports();
        }

        private void btnCheckInventory_Click(object sender, EventArgs e)
        {
            SetActivePage(btnCheckInventory, pnlCheckInventory,
                "Check Inventory", "View current stock levels");
            ForceGridLayout(); LoadAllDataFromDb(); RefreshCheckInventory();
        }

        private void btnTransactionLogs_Click(object sender, EventArgs e)
        {
            SetActivePage(btnTransactionLogs, pnlTransactionLogs,
                "Transaction Logs", "Complete record of all sales transactions");
            RefreshTransactionLogs();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        { pnlLogoutConfirm.Visible = true; pnlLogoutConfirm.BringToFront(); }

        private void btnLogoutYes_Click(object sender, EventArgs e)
        { new LoginForm().Show(); Close(); }

        private void btnLogoutNo_Click(object sender, EventArgs e)
        { pnlLogoutConfirm.Visible = false; }

        private void pnlTitleBar_MouseDown(object sender, MouseEventArgs e) =>
            dragOffset = new Point(e.X, e.Y);

        private void pnlTitleBar_MouseMove(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
                Location = new Point(Location.X + e.X - dragOffset.X,
                                     Location.Y + e.Y - dragOffset.Y);
        }

        private void btnClose_Click(object sender, EventArgs e) => Application.Exit();
        private void btnMinimize_Click(object sender, EventArgs e) => WindowState = FormWindowState.Minimized;
        private void btnMaximize_Click(object sender, EventArgs e)
        {
            WindowState = WindowState == FormWindowState.Maximized
                ? FormWindowState.Normal : FormWindowState.Maximized;
        }

        private void clockTimer_Tick(object sender, EventArgs e) =>
            lblDateTime.Text = DateTime.Now.ToString("ddd, MMM dd yyyy  |  hh:mm tt");

        private void btnPrintReport_Click(object sender, EventArgs e) => PrintReport();

        private void PrintReport()
        {
            var (from, to) = GetReportRange();
            var orders = DataBaseHelper.GetOrders(from, to);
            var expenses = DataBaseHelper.GetExpenses(from, to);

            double totalSales = orders.Sum(o => o.TotalAmount);
            double totalExp = expenses.Sum(e => e.Amount);

            _printLines = new List<string>();
            _printLines.Add("TITLE:FIDELIS RICE MILL");
            _printLines.Add("SUBTITLE:Secretary Report — " + _reportPeriod);
            _printLines.Add("DATE:Generated: " + DateTime.Now.ToString("MMMM dd, yyyy hh:mm tt"));
            _printLines.Add("DATE:Period: " + from.ToString("MM/dd/yyyy") + " – " + to.ToString("MM/dd/yyyy"));
            _printLines.Add("DIVIDER");
            _printLines.Add("HEADER:SALES SUMMARY");
            _printLines.Add("ROW:Sales (period)|₱" + totalSales.ToString("N2"));
            _printLines.Add("ROW:Expenses (period)|₱" + totalExp.ToString("N2"));
            _printLines.Add("ROW:Net (period)|₱" + (totalSales - totalExp).ToString("N2"));
            _printLines.Add("ROW:Total Orders|" + orders.Count);
            _printLines.Add("ROW:Completed Schedules|" + AppData.Schedules.Count(s => s.Status == "Completed"));
            _printLines.Add("ROW:On-going Schedules|" + AppData.Schedules.Count(s => s.Status == "On-going"));
            _printLines.Add("ROW:Pending Schedules|" + AppData.Schedules.Count(s => s.Status == "Pending"));
            _printLines.Add("SPACE");
            _printLines.Add("HEADER:INVENTORY");
            _printLines.Add("COLHEADER:Product|Rice Type|Stock (kg)|Price/kg|Status");
            foreach (var p in AppData.Products)
                _printLines.Add("TABLEROW:" + p.Name + "|" + p.RiceType + "|" +
                    p.Stock + " kg|₱" + p.Price.ToString("N2") + "|" +
                    (p.Stock <= p.Threshold ? "Low" : "OK"));
            _printLines.Add("SPACE");
            _printLines.Add("HEADER:MILLING SCHEDULE CUSTOMERS");
            _printLines.Add("COLHEADER:Customer|Milling Date|Delivery Date|Type|Qty (kg)|Status");
            foreach (var s in AppData.Schedules.OrderByDescending(x => x.ScheduleDate))
                _printLines.Add("TABLEROW:" + s.Customer.Name + "|" +
                    s.ScheduleDate.ToShortDateString() + "|" +
                    s.DeliveryDate.ToShortDateString() + "|" +
                    s.MillingType + "|" + s.QuantityKg + " kg|" + s.Status);
            _printLines.Add("SPACE");
            _printLines.Add("HEADER:SALES TRANSACTIONS (period)");
            _printLines.Add("COLHEADER:Date|Buyer|Product|Qty (kg)|Total");
            foreach (var o in orders.OrderByDescending(x => x.Date))
                _printLines.Add("TABLEROW:" + o.Date.ToShortDateString() + "|" +
                    o.Customer.Name + "|" + (o.Product?.Name ?? "-") + "|" +
                    o.QuantityKg + " kg|₱" + o.TotalAmount.ToString("N2"));

            _printDoc = new PrintDocument();
            _printDoc.PrintPage += PrintDoc_PrintPage;
            _printDoc.DocumentName = "RiceFlow Secretary Report";

            var preview = new PrintPreviewDialog { Document = _printDoc, Width = 850, Height = 700 };
            preview.ShowDialog();
        }

        private void PrintDoc_PrintPage(object sender, PrintPageEventArgs e)
        {
            Graphics g = e.Graphics;
            float margin = 60f;
            float y = margin;
            float pageWidth = e.PageBounds.Width - margin * 2;
            float lineH = 18f;

            var fontTitle = new Font("Segoe UI", 16f, FontStyle.Bold);
            var fontSubtitle = new Font("Segoe UI", 10f);
            var fontHeader = new Font("Segoe UI", 9f, FontStyle.Bold);
            var fontNormal = new Font("Segoe UI", 8.5f);
            var fontDate = new Font("Segoe UI", 8f, FontStyle.Italic);
            var headerBg = new SolidBrush(Color.FromArgb(220, 220, 220));
            var colHeaderBg = new SolidBrush(Color.FromArgb(180, 180, 180));
            var pen = new Pen(Color.Black, 0.5f);
            var thinpen = new Pen(Color.LightGray, 0.5f);

            foreach (string line in _printLines)
            {
                if (y > e.PageBounds.Height - margin) break;
                if (line.StartsWith("TITLE:"))
                {
                    string t = line.Substring(6);
                    SizeF sz = g.MeasureString(t, fontTitle);
                    g.DrawString(t, fontTitle, Brushes.Black, margin + (pageWidth - sz.Width) / 2, y);
                    y += sz.Height + 2;
                }
                else if (line.StartsWith("SUBTITLE:"))
                {
                    string t = line.Substring(9);
                    SizeF sz = g.MeasureString(t, fontSubtitle);
                    g.DrawString(t, fontSubtitle, Brushes.Gray, margin + (pageWidth - sz.Width) / 2, y);
                    y += sz.Height + 2;
                }
                else if (line.StartsWith("DATE:"))
                {
                    string t = line.Substring(5);
                    SizeF sz = g.MeasureString(t, fontDate);
                    g.DrawString(t, fontDate, Brushes.Gray, margin + (pageWidth - sz.Width) / 2, y);
                    y += sz.Height + 4;
                }
                else if (line == "DIVIDER") { g.DrawLine(pen, margin, y, margin + pageWidth, y); y += 8; }
                else if (line == "SPACE") { y += 10; }
                else if (line.StartsWith("HEADER:"))
                {
                    y += 4;
                    g.FillRectangle(headerBg, margin, y, pageWidth, lineH + 4);
                    g.DrawString(line.Substring(7), fontHeader, Brushes.Black, margin + 4, y + 2);
                    y += lineH + 6;
                }
                else if (line.StartsWith("ROW:"))
                {
                    string[] p2 = line.Substring(4).Split('|');
                    if (p2.Length >= 2)
                    {
                        g.DrawString(p2[0], fontNormal, Brushes.Black, margin + 4, y);
                        SizeF vs = g.MeasureString(p2[1], fontNormal);
                        g.DrawString(p2[1], fontNormal, Brushes.Black, margin + pageWidth - vs.Width, y);
                        g.DrawLine(thinpen, margin, y + lineH - 2, margin + pageWidth, y + lineH - 2);
                    }
                    y += lineH;
                }
                else if (line.StartsWith("COLHEADER:"))
                {
                    string[] cols = line.Substring(10).Split('|');
                    float cw = pageWidth / cols.Length;
                    g.FillRectangle(colHeaderBg, margin, y, pageWidth, lineH + 2);
                    for (int i = 0; i < cols.Length; i++)
                        g.DrawString(cols[i], fontHeader, Brushes.Black, margin + cw * i + 2, y + 1);
                    y += lineH + 4;
                }
                else if (line.StartsWith("TABLEROW:"))
                {
                    string[] cols = line.Substring(9).Split('|');
                    float cw = pageWidth / cols.Length;
                    for (int i = 0; i < cols.Length; i++)
                        g.DrawString(cols[i], fontNormal, Brushes.Black, margin + cw * i + 2, y);
                    g.DrawLine(thinpen, margin, y + lineH - 2, margin + pageWidth, y + lineH - 2);
                    y += lineH;
                }
            }

            fontTitle.Dispose(); fontSubtitle.Dispose(); fontHeader.Dispose();
            fontNormal.Dispose(); fontDate.Dispose();
            headerBg.Dispose(); colHeaderBg.Dispose(); pen.Dispose(); thinpen.Dispose();
        }
    }
}