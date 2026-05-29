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
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to load data from database: " + ex.Message,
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

            pnlAddSale.Location = new Point(
                pnlSidebar.Width + (this.ClientSize.Width - pnlSidebar.Width - pnlAddSale.Width) / 2,
                pnlTitleBar.Height + pnlTopBar.Height + (this.ClientSize.Height - pnlTitleBar.Height - pnlTopBar.Height - pnlAddSale.Height) / 2);

            ResizeReportsLayout();
        }

        private void ResizeReportsLayout()
        {
            if (pnlReportsGrid == null || dgvReports == null || pnlSalesBarChart == null) return;

            int availableWidth = pnlReportsGrid.Width - 40;

            dgvReports.Size = new Size(availableWidth, 220);
            dgvReports.Location = new Point(20, 10);

            pnlSalesBarChart.Size = new Size(availableWidth, 270);
            pnlSalesBarChart.Location = new Point(20, 245);

            pnlSalesBarChartScroll.Size = new Size(availableWidth - 10, 232);

            int productCount = Math.Max(1, AppData.Products.Count);
            int minWidth = pnlSalesBarChartScroll.Width - 5;
            int dynamicWidth = Math.Max(minWidth, productCount * 80);
            chartSalesPerProduct.Size = new Size(dynamicWidth, 228);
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

            pnlPOSGrid.Dock = DockStyle.None;
            pnlPOSGrid.Location = new Point(0, 60);
            pnlPOSGrid.Size = new Size(pnlPOS.Width, pnlPOS.Height - 60);
            dgvSalesHistory.Dock = DockStyle.None;
            dgvSalesHistory.Location = new Point(20, 10);
            dgvSalesHistory.Size = new Size(pnlPOSGrid.Width - 40, pnlPOSGrid.Height - 30);
            dgvSalesHistory.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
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
            dgvCheckInventory.Columns.Add("InvPrice", "Price/kg (P)");
            dgvCheckInventory.Columns.Add("InvThreshold", "Low Stock (kg)");
            dgvCheckInventory.Columns.Add("InvStatus", "Status");
            dgvCheckInventory.Columns["InvName"].Width = 180;
            dgvCheckInventory.Columns["InvType"].Width = 110;
            dgvCheckInventory.Columns["InvStock"].Width = 100;
            dgvCheckInventory.Columns["InvPrice"].Width = 100;
            dgvCheckInventory.Columns["InvThreshold"].Width = 120;
            dgvCheckInventory.Columns["InvStatus"].Width = 90;

            dgvSalesHistory.Columns.Clear();
            dgvSalesHistory.Columns.Add("SHDate", "Date");
            dgvSalesHistory.Columns.Add("SHBuyer", "Buyer Name");
            dgvSalesHistory.Columns.Add("SHProduct", "Product");
            dgvSalesHistory.Columns.Add("SHQty", "Qty (kg)");
            dgvSalesHistory.Columns.Add("SHPrice", "Price/kg (P)");
            dgvSalesHistory.Columns.Add("SHTotal", "Total (P)");
            dgvSalesHistory.Columns["SHDate"].Width = 100;
            dgvSalesHistory.Columns["SHBuyer"].Width = 150;
            dgvSalesHistory.Columns["SHProduct"].Width = 150;
            dgvSalesHistory.Columns["SHQty"].Width = 80;
            dgvSalesHistory.Columns["SHPrice"].Width = 90;
            dgvSalesHistory.Columns["SHTotal"].Width = 100;

            dgvTransactionLogs.Columns.Clear();
            dgvTransactionLogs.Columns.Add("TLId", "#");
            dgvTransactionLogs.Columns.Add("TLDate", "Date");
            dgvTransactionLogs.Columns.Add("TLBuyer", "Buyer Name");
            dgvTransactionLogs.Columns.Add("TLProduct", "Product");
            dgvTransactionLogs.Columns.Add("TLQty", "Qty (kg)");
            dgvTransactionLogs.Columns.Add("TLPrice", "Price/kg (P)");
            dgvTransactionLogs.Columns.Add("TLTotal", "Total (P)");
            dgvTransactionLogs.Columns.Add("TLStatus", "Status");
            dgvTransactionLogs.Columns["TLId"].Width = 40;
            dgvTransactionLogs.Columns["TLDate"].Width = 120;
            dgvTransactionLogs.Columns["TLBuyer"].Width = 150;
            dgvTransactionLogs.Columns["TLProduct"].Width = 150;
            dgvTransactionLogs.Columns["TLQty"].Width = 80;
            dgvTransactionLogs.Columns["TLPrice"].Width = 90;
            dgvTransactionLogs.Columns["TLTotal"].Width = 100;
            dgvTransactionLogs.Columns["TLStatus"].Width = 90;
        }

        private void RefreshDashboard()
        {
            int totalCustomers = AppData.Schedules.Count;
            int ordersToday = AppData.Orders.Count(o => o.Date.Date == DateTime.Today);
            double totalStock = AppData.Products.Sum(p => p.Stock);
            double salesToday = AppData.Orders.Where(o => o.Date.Date == DateTime.Today).Sum(o => o.TotalAmount);

            lblCard1Value.Text = "P" + salesToday.ToString("N0");
            lblCard2Value.Text = ordersToday.ToString();
            lblCard3Value.Text = totalStock + " kg";
            lblCard4Value.Text = totalCustomers.ToString();

            dgvLowStock.Rows.Clear();
            foreach (var p in AppData.Products.Where(p => p.Stock <= p.Threshold))
                dgvLowStock.Rows.Add(p.Name, p.Stock + " kg", "Low");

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
                    try
                    {
                        sched.Status = next;
                        DataBaseHelper.UpdateMillingSchedule(sched);

                        DataBaseHelper.LogActivity(
                            AppData.CurrentUserId,
                            $"Updated customer {sched.Customer.Name} status to {next}",
                            "Update Schedule");

                        LoadAllDataFromDb();
                        RefreshCustomersGrid();
                        RefreshDashboard();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Failed to update status: " + ex.Message,
                            "DB Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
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
            double totalSales = AppData.Orders.Sum(o => o.TotalAmount);
            double salesToday = AppData.Orders.Where(o => o.Date.Date == DateTime.Today).Sum(o => o.TotalAmount);

            dgvReports.Rows.Add("Sales Today", "P" + salesToday.ToString("N2"));
            dgvReports.Rows.Add("Total Revenue", "P" + totalSales.ToString("N2"));
            dgvReports.Rows.Add("Total Orders", AppData.Orders.Count);
            dgvReports.Rows.Add("Completed Schedules", completed);
            dgvReports.Rows.Add("Pending Schedules", pending);
            dgvReports.Rows.Add("Total Milling Quantity (kg)", totalQty + " kg");
            dgvReports.Rows.Add("Total Products in Inventory", AppData.Products.Count);

            foreach (var p in AppData.Products)
                dgvReports.Rows.Add($"  {p.Name} - Current Stock", p.Stock + " kg (" + (p.Stock <= p.Threshold ? "Low" : "OK") + ")");

            dgvReports.Rows.Add("Total Stock (kg)", totalStock + " kg");
            dgvReports.Rows.Add("Low Stock Items", lowStockCount);

            var types = AppData.Schedules.GroupBy(s => s.MillingType);
            foreach (var t in types)
                dgvReports.Rows.Add($"  {t.Key} - Schedule Count", t.Count());

            ResizeReportsLayout();
            PopulateSalesBarChart();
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
            int minWidth = pnlSalesBarChartScroll.Width - 5;
            int dynamicWidth = Math.Max(minWidth, productCount * 80);
            chartSalesPerProduct.Size = new Size(dynamicWidth, chartSalesPerProduct.Height);
        }

        private void RefreshCheckInventory()
        {
            dgvCheckInventory.Rows.Clear();
            foreach (var p in AppData.Products)
            {
                string status = p.Stock <= p.Threshold ? "Low" : "OK";
                dgvCheckInventory.Rows.Add(p.Name, p.RiceType, p.Stock + " kg", "P" + p.Price, p.Threshold + " kg", status);
            }
            lblInventoryCount.Text = "Total Products: " + AppData.Products.Count;
        }

        private void RefreshPOS()
        {
            cmbSaleProduct.Items.Clear();
            foreach (var p in AppData.Products)
                cmbSaleProduct.Items.Add(p.Name);

            double salesToday = AppData.Orders.Where(o => o.Date.Date == DateTime.Today).Sum(o => o.TotalAmount);
            lblSalesToday.Text = "Sales Today: P" + salesToday.ToString("N2");

            dgvSalesHistory.Rows.Clear();
            foreach (var o in AppData.Orders.OrderByDescending(o => o.Date))
                dgvSalesHistory.Rows.Add(
                    o.Date.ToShortDateString(),
                    o.Customer.Name,
                    o.Product?.Name ?? "-",
                    o.QuantityKg + " kg",
                    "P" + (o.Product?.Price ?? 0).ToString("N2"),
                    "P" + o.TotalAmount.ToString("N2"));

            lblSalesCount.Text = "Total Sales: " + AppData.Orders.Count;
        }

        private void RefreshTransactionLogs()
        {
            try
            {
                var logs = DataBaseHelper.GetTransactionLogs();
                dgvTransactionLogs.Rows.Clear();
                int rowNum = 1;
                foreach (var tl in logs)
                    dgvTransactionLogs.Rows.Add(
                        rowNum++,
                        tl.Date.ToString("MM/dd/yyyy hh:mm tt"),
                        tl.CustomerName,
                        tl.ProductName,
                        tl.QuantityKg + " kg",
                        "P" + tl.PricePerKg.ToString("N2"),
                        "P" + tl.TotalAmount.ToString("N2"),
                        tl.Status);
                lblTransactionCount.Text = "Total Transactions: " + logs.Count;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to load transaction logs: " + ex.Message,
                    "DB Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void cmbSaleProduct_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbSaleProduct.SelectedIndex >= 0)
            {
                var product = AppData.Products[cmbSaleProduct.SelectedIndex];
                txtSalePrice.Text = product.Price.ToString("N2");
                lblAvailableStock.Text = "Available: " + product.Stock + " kg";
            }
        }

        private void txtSaleQty_TextChanged(object sender, EventArgs e)
        {
            if (double.TryParse(txtSaleQty.Text, out double qty) && cmbSaleProduct.SelectedIndex >= 0)
            {
                var product = AppData.Products[cmbSaleProduct.SelectedIndex];
                double total = qty * product.Price;
                lblSaleTotal.Text = "Total: P" + total.ToString("N2");
            }
            else
            {
                lblSaleTotal.Text = "Total: P0.00";
            }
        }

        private void btnSaveSale_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtSaleBuyer.Text))
            { MessageBox.Show("Buyer name is required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning); txtSaleBuyer.Focus(); return; }

            if (cmbSaleProduct.SelectedIndex == -1)
            { MessageBox.Show("Please select a product.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning); cmbSaleProduct.Focus(); return; }

            if (!double.TryParse(txtSaleQty.Text, out double qty) || qty <= 0)
            { MessageBox.Show("Enter a valid quantity.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning); txtSaleQty.Focus(); return; }

            var product = AppData.Products[cmbSaleProduct.SelectedIndex];

            if (qty > product.Stock)
            { MessageBox.Show($"Insufficient stock. Available: {product.Stock} kg.", "Stock Error", MessageBoxButtons.OK, MessageBoxIcon.Warning); txtSaleQty.Focus(); return; }

            double total = qty * product.Price;

            try
            {
                var cust = new Customer
                {
                    Name = txtSaleBuyer.Text.Trim(),
                    Address = "-",
                    ContactNumber = "-"
                };
                DataBaseHelper.AddCustomer(cust);

                var order = new Order
                {
                    Customer = cust,
                    Product = product,
                    QuantityKg = qty,
                    TotalAmount = total,
                    Date = DateTime.Now,
                    Status = "Completed"
                };
                DataBaseHelper.AddOrder(order);

                product.Stock -= qty;
                DataBaseHelper.UpdateProduct(product);

                DataBaseHelper.LogTransaction(
                    order.Id,
                    cust.Id,
                    product.Id,
                    AppData.CurrentUserId,
                    "Sale",
                    qty,
                    product.Price,
                    total,
                    "Completed");

                DataBaseHelper.LogActivity(
                    AppData.CurrentUserId,
                    $"Recorded sale: {product.Name} {qty}kg to {cust.Name}",
                    "Sale");

                txtSaleBuyer.Clear();
                cmbSaleProduct.SelectedIndex = -1;
                txtSaleQty.Clear();
                txtSalePrice.Clear();
                lblAvailableStock.Text = "Available: -";
                lblSaleTotal.Text = "Total: P0.00";

                pnlAddSale.Visible = false;

                LoadAllDataFromDb();
                RefreshPOS();
                RefreshDashboard();

                MessageBox.Show("Sale recorded successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to save sale: " + ex.Message,
                    "DB Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancelSale_Click(object sender, EventArgs e)
        {
            pnlAddSale.Visible = false;
        }

        private void btnNewSale_Click(object sender, EventArgs e)
        {
            txtSaleBuyer.Clear();
            cmbSaleProduct.SelectedIndex = -1;
            txtSaleQty.Clear();
            txtSalePrice.Clear();
            lblAvailableStock.Text = "Available: -";
            lblSaleTotal.Text = "Total: P0.00";
            pnlAddSale.Visible = true;
            pnlAddSale.BringToFront();
        }

        private void btnDashboard_Click(object sender, EventArgs e)
        {
            SetActivePage(btnDashboard, pnlDashboard, "Dashboard", "Overview of today's operations");
            LoadAllDataFromDb();
            RefreshDashboard();
        }

        private void btnPOS_Click(object sender, EventArgs e)
        {
            SetActivePage(btnPOS, pnlPOS, "POS / Sales", "Record rice sales and update inventory");
            ForceGridLayout();
            LoadAllDataFromDb();
            RefreshPOS();
        }

        private void btnCustomers_Click(object sender, EventArgs e)
        {
            SetActivePage(btnCustomers, pnlCustomers, "Customers", "View and manage milling schedule customers");
            ForceGridLayout();
            LoadAllDataFromDb();
            RefreshCustomersGrid();
        }

        private void btnReports_Click(object sender, EventArgs e)
        {
            SetActivePage(btnReports, pnlReports, "Reports", "Sales and customer summary reports");
            ForceGridLayout();
            LoadAllDataFromDb();
            RefreshReports();
        }

        private void btnCheckInventory_Click(object sender, EventArgs e)
        {
            SetActivePage(btnCheckInventory, pnlCheckInventory, "Check Inventory", "View current stock levels");
            ForceGridLayout();
            LoadAllDataFromDb();
            RefreshCheckInventory();
        }

        private void btnTransactionLogs_Click(object sender, EventArgs e)
        {
            SetActivePage(btnTransactionLogs, pnlTransactionLogs, "Transaction Logs", "Complete record of all sales transactions");
            RefreshTransactionLogs();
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

        private void PrintReport()
        {
            int completed = AppData.Schedules.Count(s => s.Status == "Completed");
            int pending = AppData.Schedules.Count(s => s.Status == "Pending");
            double totalSales = AppData.Orders.Sum(o => o.TotalAmount);
            double salesToday = AppData.Orders.Where(o => o.Date.Date == DateTime.Today).Sum(o => o.TotalAmount);
            double totalStock = AppData.Products.Sum(p => p.Stock);

            _printLines = new List<string>();
            _printLines.Add("TITLE:FIDELIS RICE MILL");
            _printLines.Add("SUBTITLE:Secretary Report");
            _printLines.Add("DATE:Generated: " + DateTime.Now.ToString("MMMM dd, yyyy hh:mm tt"));
            _printLines.Add("DIVIDER");
            _printLines.Add("HEADER:SALES SUMMARY");
            _printLines.Add("ROW:Sales Today|P" + salesToday.ToString("N2"));
            _printLines.Add("ROW:Total Revenue|P" + totalSales.ToString("N2"));
            _printLines.Add("ROW:Total Orders|" + AppData.Orders.Count);
            _printLines.Add("ROW:Completed Schedules|" + completed);
            _printLines.Add("ROW:Pending Schedules|" + pending);
            _printLines.Add("ROW:Total Milling Qty (kg)|" + AppData.Schedules.Sum(s => s.QuantityKg) + " kg");
            _printLines.Add("ROW:Total Stock (kg)|" + totalStock + " kg");
            _printLines.Add("ROW:Low Stock Items|" + AppData.Products.Count(p => p.Stock <= p.Threshold));
            _printLines.Add("SPACE");
            _printLines.Add("HEADER:INVENTORY");
            _printLines.Add("COLHEADER:Product Name|Rice Type|Stock (kg)|Price/kg|Status");
            foreach (var p in AppData.Products)
                _printLines.Add("TABLEROW:" + p.Name + "|" + p.RiceType + "|" + p.Stock + " kg|P" + p.Price.ToString("N2") + "|" + (p.Stock <= p.Threshold ? "Low" : "OK"));
            _printLines.Add("SPACE");
            _printLines.Add("HEADER:MILLING SCHEDULE CUSTOMERS");
            _printLines.Add("COLHEADER:Customer|Date|Type|Qty (kg)|Status");
            foreach (var s in AppData.Schedules.OrderByDescending(x => x.ScheduleDate))
                _printLines.Add("TABLEROW:" + s.Customer.Name + "|" + s.ScheduleDate.ToShortDateString() + "|" + s.MillingType + "|" + s.QuantityKg + " kg|" + s.Status);
            _printLines.Add("SPACE");
            _printLines.Add("HEADER:SALES TRANSACTIONS");
            _printLines.Add("COLHEADER:Date|Buyer|Product|Qty (kg)|Total");
            foreach (var o in AppData.Orders.OrderByDescending(x => x.Date))
                _printLines.Add("TABLEROW:" + o.Date.ToShortDateString() + "|" + o.Customer.Name + "|" + (o.Product?.Name ?? "-") + "|" + o.QuantityKg + " kg|P" + o.TotalAmount.ToString("N2"));

            _printDoc = new PrintDocument();
            _printDoc.PrintPage += PrintDoc_PrintPage;
            _printDoc.DocumentName = "RiceFlow Secretary Report";

            PrintPreviewDialog preview = new PrintPreviewDialog();
            preview.Document = _printDoc;
            preview.Width = 850;
            preview.Height = 700;
            preview.ShowDialog();
        }

        private void PrintDoc_PrintPage(object sender, PrintPageEventArgs e)
        {
            Graphics g = e.Graphics;
            float margin = 60f;
            float y = margin;
            float pageWidth = e.PageBounds.Width - margin * 2;
            float lineH = 18f;

            Font fontTitle = new Font("Segoe UI", 16f, FontStyle.Bold);
            Font fontSubtitle = new Font("Segoe UI", 10f, FontStyle.Regular);
            Font fontHeader = new Font("Segoe UI", 9f, FontStyle.Bold);
            Font fontNormal = new Font("Segoe UI", 8.5f, FontStyle.Regular);
            Font fontDate = new Font("Segoe UI", 8f, FontStyle.Italic);

            Brush black = Brushes.Black;
            Brush gray = Brushes.Gray;
            Pen pen = new Pen(Color.Black, 0.5f);
            Pen thinpen = new Pen(Color.LightGray, 0.5f);
            SolidBrush headerBg = new SolidBrush(Color.FromArgb(220, 220, 220));
            SolidBrush colHeaderBg = new SolidBrush(Color.FromArgb(180, 180, 180));

            foreach (string line in _printLines)
            {
                if (y > e.PageBounds.Height - margin) break;

                if (line.StartsWith("TITLE:"))
                {
                    string text = line.Substring(6);
                    SizeF sz = g.MeasureString(text, fontTitle);
                    g.DrawString(text, fontTitle, black, margin + (pageWidth - sz.Width) / 2, y);
                    y += sz.Height + 2;
                }
                else if (line.StartsWith("SUBTITLE:"))
                {
                    string text = line.Substring(9);
                    SizeF sz = g.MeasureString(text, fontSubtitle);
                    g.DrawString(text, fontSubtitle, gray, margin + (pageWidth - sz.Width) / 2, y);
                    y += sz.Height + 2;
                }
                else if (line.StartsWith("DATE:"))
                {
                    string text = line.Substring(5);
                    SizeF sz = g.MeasureString(text, fontDate);
                    g.DrawString(text, fontDate, gray, margin + (pageWidth - sz.Width) / 2, y);
                    y += sz.Height + 4;
                }
                else if (line == "DIVIDER")
                {
                    g.DrawLine(pen, margin, y, margin + pageWidth, y);
                    y += 8;
                }
                else if (line == "SPACE")
                {
                    y += 10;
                }
                else if (line.StartsWith("HEADER:"))
                {
                    string text = line.Substring(7);
                    y += 4;
                    g.FillRectangle(headerBg, margin, y, pageWidth, lineH + 4);
                    g.DrawString(text, fontHeader, black, margin + 4, y + 2);
                    y += lineH + 6;
                }
                else if (line.StartsWith("ROW:"))
                {
                    string[] parts = line.Substring(4).Split('|');
                    if (parts.Length >= 2)
                    {
                        g.DrawString(parts[0], fontNormal, black, margin + 4, y);
                        SizeF valSz = g.MeasureString(parts[1], fontNormal);
                        g.DrawString(parts[1], fontNormal, black, margin + pageWidth - valSz.Width, y);
                        g.DrawLine(thinpen, margin, y + lineH - 2, margin + pageWidth, y + lineH - 2);
                    }
                    y += lineH;
                }
                else if (line.StartsWith("COLHEADER:"))
                {
                    string[] cols = line.Substring(10).Split('|');
                    float colW = pageWidth / cols.Length;
                    g.FillRectangle(colHeaderBg, margin, y, pageWidth, lineH + 2);
                    for (int i = 0; i < cols.Length; i++)
                        g.DrawString(cols[i], fontHeader, black, margin + colW * i + 2, y + 1);
                    y += lineH + 4;
                }
                else if (line.StartsWith("TABLEROW:"))
                {
                    string[] cols = line.Substring(9).Split('|');
                    float colW = pageWidth / cols.Length;
                    for (int i = 0; i < cols.Length; i++)
                        g.DrawString(cols[i], fontNormal, black, margin + colW * i + 2, y);
                    g.DrawLine(thinpen, margin, y + lineH - 2, margin + pageWidth, y + lineH - 2);
                    y += lineH;
                }
            }

            fontTitle.Dispose();
            fontSubtitle.Dispose();
            fontHeader.Dispose();
            fontNormal.Dispose();
            fontDate.Dispose();
            headerBg.Dispose();
            colHeaderBg.Dispose();
            pen.Dispose();
            thinpen.Dispose();
        }

        private void btnPrintReport_Click(object sender, EventArgs e)
        {
            PrintReport();
        }

        private void clockTimer_Tick(object sender, EventArgs e)
        {
            lblDateTime.Text = DateTime.Now.ToString("ddd, MMM dd yyyy  |  hh:mm tt");
        }
    }
}