using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace RiceFlow_Management_System
{
    public partial class StaffForm : Form
    {
        private Point dragOffset;

        public StaffForm()
        {
            InitializeComponent();
        }

        private void StaffForm_Load(object sender, EventArgs e)
        {
            clockTimer.Start();
            SetupColumns();
            SetActivePage(btnDashboard, pnlDashboard, "Dashboard", "Overview of today's operations");
            LoadAllDataFromDb();
            RefreshDashboard();

            btnClose.Location = new Point(pnlTitleBar.Width - 32, 0);
            btnMaximize.Location = new Point(pnlTitleBar.Width - 64, 0);
            btnMinimize.Location = new Point(pnlTitleBar.Width - 96, 0);

            lblUsername.Text = AppData.CurrentFullName;
            lblRole.Text = AppData.CurrentRole;
        }

        private void LoadAllDataFromDb()
        {
            try
            {
                AppData.Products = DataBaseHelper.GetProducts();
                AppData.Schedules = DataBaseHelper.GetMillingSchedules();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to load data from database: " + ex.Message,
                    "DB Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void StaffForm_Resize(object sender, EventArgs e)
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

            pnlAddMilling.Location = new Point(
                pnlSidebar.Width + (this.ClientSize.Width - pnlSidebar.Width - pnlAddMilling.Width) / 2,
                pnlTitleBar.Height + pnlTopBar.Height + (this.ClientSize.Height - pnlTitleBar.Height - pnlTopBar.Height - pnlAddMilling.Height) / 2);

            pnlAddProduct.Location = new Point(
                pnlSidebar.Width + (this.ClientSize.Width - pnlSidebar.Width - pnlAddProduct.Width) / 2,
                pnlTitleBar.Height + pnlTopBar.Height + (this.ClientSize.Height - pnlTitleBar.Height - pnlTopBar.Height - pnlAddProduct.Height) / 2);

            pnlRestock.Location = new Point(
                pnlSidebar.Width + (this.ClientSize.Width - pnlSidebar.Width - pnlRestock.Width) / 2,
                pnlTitleBar.Height + pnlTopBar.Height + (this.ClientSize.Height - pnlTitleBar.Height - pnlTopBar.Height - pnlRestock.Height) / 2);
        }

        private void SetActivePage(Button activeBtn, Panel activePanel, string title, string subtitle)
        {
            pnlDashboard.Visible = false;
            pnlMillingSchedule.Visible = false;
            pnlInventory.Visible = false;
            pnlAddProduct.Visible = false;
            pnlAddMilling.Visible = false;
            pnlRestock.Visible = false;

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
            dgvMillingSchedule.Columns.Clear();
            dgvMillingSchedule.Columns.Add("SchedId", "#");
            dgvMillingSchedule.Columns.Add("CustName", "Customer Name");
            dgvMillingSchedule.Columns.Add("Address", "Address");
            dgvMillingSchedule.Columns.Add("Contact", "Contact");
            dgvMillingSchedule.Columns.Add("Date", "Milling Date");
            dgvMillingSchedule.Columns.Add("Delivery", "Delivery Date");
            dgvMillingSchedule.Columns.Add("Type", "Milling Type");
            dgvMillingSchedule.Columns.Add("Qty", "Qty (kg)");
            dgvMillingSchedule.Columns.Add("Status", "Status");

            DataGridViewButtonColumn editBtn = new DataGridViewButtonColumn();
            editBtn.Name = "Edit";
            editBtn.HeaderText = "Action";
            editBtn.Text = "Edit";
            editBtn.UseColumnTextForButtonValue = true;
            editBtn.FlatStyle = FlatStyle.Flat;
            editBtn.Width = 70;
            dgvMillingSchedule.Columns.Add(editBtn);

            dgvMillingSchedule.Columns["SchedId"].Width = 40;
            dgvMillingSchedule.Columns["CustName"].Width = 130;
            dgvMillingSchedule.Columns["Address"].Width = 120;
            dgvMillingSchedule.Columns["Contact"].Width = 100;
            dgvMillingSchedule.Columns["Date"].Width = 90;
            dgvMillingSchedule.Columns["Delivery"].Width = 90;
            dgvMillingSchedule.Columns["Type"].Width = 90;
            dgvMillingSchedule.Columns["Qty"].Width = 80;
            dgvMillingSchedule.Columns["Status"].Width = 80;
            dgvMillingSchedule.ReadOnly = false;
            dgvMillingSchedule.CellClick += dgvMillingSchedule_CellClick;

            dgvInventory.Columns.Clear();
            dgvInventory.Columns.Add("ProdName", "Product Name");
            dgvInventory.Columns.Add("RiceType", "Rice Type");
            dgvInventory.Columns.Add("Stock", "Stock (kg)");
            dgvInventory.Columns.Add("Price", "Price/kg (₱)");
            dgvInventory.Columns.Add("Threshold", "Low Stock (kg)");
            dgvInventory.Columns.Add("StockStatus", "Status");

            DataGridViewButtonColumn deleteBtn = new DataGridViewButtonColumn();
            deleteBtn.Name = "Delete";
            deleteBtn.HeaderText = "Action";
            deleteBtn.Text = "Delete";
            deleteBtn.UseColumnTextForButtonValue = true;
            deleteBtn.FlatStyle = FlatStyle.Flat;
            deleteBtn.Width = 70;
            dgvInventory.Columns.Add(deleteBtn);

            dgvInventory.Columns["ProdName"].Width = 160;
            dgvInventory.Columns["RiceType"].Width = 100;
            dgvInventory.Columns["Stock"].Width = 90;
            dgvInventory.Columns["Price"].Width = 90;
            dgvInventory.Columns["Threshold"].Width = 110;
            dgvInventory.Columns["StockStatus"].Width = 80;
            dgvInventory.ReadOnly = false;
            dgvInventory.CellClick += dgvInventory_CellClick;

            dgvLowStock.Columns.Clear();
            dgvLowStock.Columns.Add("LSProduct", "Product");
            dgvLowStock.Columns.Add("LSStock", "Stock");
            dgvLowStock.Columns.Add("LSStatus", "Status");
            dgvLowStock.Columns["LSProduct"].Width = 160;
            dgvLowStock.Columns["LSStock"].Width = 80;
            dgvLowStock.Columns["LSStatus"].Width = 80;

            dgvRecentMilling.Columns.Clear();
            dgvRecentMilling.Columns.Add("RMCust", "Customer");
            dgvRecentMilling.Columns.Add("RMType", "Type");
            dgvRecentMilling.Columns.Add("RMDate", "Date");
            dgvRecentMilling.Columns.Add("RMStatus", "Status");
            dgvRecentMilling.Columns["RMCust"].Width = 140;
            dgvRecentMilling.Columns["RMType"].Width = 80;
            dgvRecentMilling.Columns["RMDate"].Width = 90;
            dgvRecentMilling.Columns["RMStatus"].Width = 70;
        }

        private void ForceGridLayout()
        {
            pnlMillingGrid.Dock = DockStyle.None;
            pnlMillingGrid.Location = new Point(0, 60);
            pnlMillingGrid.Size = new Size(pnlMillingSchedule.Width, pnlMillingSchedule.Height - 60);
            dgvMillingSchedule.Dock = DockStyle.None;
            dgvMillingSchedule.Location = new Point(20, 10);
            dgvMillingSchedule.Size = new Size(pnlMillingGrid.Width - 40, pnlMillingGrid.Height - 30);
            dgvMillingSchedule.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;

            pnlInventoryGrid.Dock = DockStyle.None;
            pnlInventoryGrid.Location = new Point(0, 60);
            pnlInventoryGrid.Size = new Size(pnlInventory.Width, pnlInventory.Height - 60);
            dgvInventory.Dock = DockStyle.None;
            dgvInventory.Location = new Point(20, 10);
            dgvInventory.Size = new Size(pnlInventoryGrid.Width - 40, pnlInventoryGrid.Height - 30);
            dgvInventory.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        }

        private void RefreshDashboard()
        {
            double totalStock = AppData.Products.Sum(p => p.Stock);
            int lowStockCount = AppData.Products.Count(p => p.Stock <= p.Threshold);
            int pendingCount = AppData.Schedules.Count(s => s.Status == "Pending");

            lblCard1Value.Text = totalStock + " kg";
            lblCard2Value.Text = AppData.Products.Count.ToString();
            lblCard3Value.Text = pendingCount.ToString();
            lblCard4Value.Text = lowStockCount.ToString();

            dgvLowStock.Rows.Clear();
            foreach (var p in AppData.Products.Where(p => p.Stock <= p.Threshold))
                dgvLowStock.Rows.Add(p.Name, p.Stock + " kg", "⚠ Low");

            dgvRecentMilling.Rows.Clear();
            foreach (var s in AppData.Schedules.OrderByDescending(s => s.ScheduleDate).Take(5))
                dgvRecentMilling.Rows.Add(s.Customer.Name, s.MillingType, s.ScheduleDate.ToShortDateString(), s.Status);
        }

        private void RefreshMillingGrid()
        {
            dgvMillingSchedule.Rows.Clear();
            foreach (var s in AppData.Schedules)
                dgvMillingSchedule.Rows.Add(
                    s.Id, s.Customer.Name, s.Customer.Address, s.Customer.ContactNumber,
                    s.ScheduleDate.ToShortDateString(),
                    s.DeliveryDate.ToShortDateString(),
                    s.MillingType, s.QuantityKg + " kg", s.Status);
            lblMillingCount.Text = "Total Schedules: " + AppData.Schedules.Count;
        }

        private void RefreshInventoryGrid()
        {
            dgvInventory.Rows.Clear();
            foreach (var p in AppData.Products)
            {
                string status = p.Stock <= p.Threshold ? "⚠ Low" : "✓ OK";
                dgvInventory.Rows.Add(p.Name, p.RiceType, p.Stock + " kg", "₱" + p.Price, p.Threshold + " kg", status);
            }
            lblInventoryCount.Text = "Total Products: " + AppData.Products.Count;

            cmbRestockProduct.Items.Clear();
            foreach (var p in AppData.Products)
                cmbRestockProduct.Items.Add(p.Name);
        }

        private void btnDashboard_Click(object sender, EventArgs e)
        {
            SetActivePage(btnDashboard, pnlDashboard, "Dashboard", "Overview of today's operations");
            LoadAllDataFromDb();
            RefreshDashboard();
        }

        private void btnMillingSchedule_Click(object sender, EventArgs e)
        {
            SetActivePage(btnMillingSchedule, pnlMillingSchedule, "Milling Schedule", "Manage rice milling schedules");
            ForceGridLayout();
            LoadAllDataFromDb();
            RefreshMillingGrid();
        }

        private void btnInventory_Click(object sender, EventArgs e)
        {
            SetActivePage(btnInventory, pnlInventory, "Inventory", "Track and manage rice stock levels");
            ForceGridLayout();
            LoadAllDataFromDb();
            RefreshInventoryGrid();
        }

        private void btnAddMilling_Click(object sender, EventArgs e)
        {
            txtMCustName.Clear();
            txtMAddress.Clear();
            txtMContact.Clear();
            dtpDeliveryDate.Value = DateTime.Now;
            cmbMType.SelectedIndex = -1;
            txtMQty.Clear();
            pnlAddMilling.Visible = true;
            pnlAddMilling.BringToFront();
        }

        private void btnSaveMilling_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMCustName.Text))
            { MessageBox.Show("Customer name is required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning); txtMCustName.Focus(); return; }

            if (string.IsNullOrWhiteSpace(txtMAddress.Text))
            { MessageBox.Show("Address is required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning); txtMAddress.Focus(); return; }

            if (string.IsNullOrWhiteSpace(txtMContact.Text))
            {
                MessageBox.Show("Contact number cannot be empty.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMContact.Focus(); return;
            }

            if (!(txtMContact.Text.Length == 11 && txtMContact.Text.StartsWith("09")) &&
            !(txtMContact.Text.Length == 13 && txtMContact.Text.StartsWith("+63")))
            {
                MessageBox.Show("Enter a valid contact number (09XXXXXXXXX or +63XXXXXXXXXX).", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMContact.Focus(); return;
            }

            if (dtpMDate.Value.Date < DateTime.Today)
            { MessageBox.Show("Schedule date cannot be in the past.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }

            if (cmbMType.SelectedIndex == -1)
            { MessageBox.Show("Please select milling type.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning); cmbMType.Focus(); return; }

            if (!double.TryParse(txtMQty.Text, out double qty) || qty <= 0)
            { MessageBox.Show("Enter a valid quantity.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning); txtMQty.Focus(); return; }

            try
            {
                var cust = new Customer
                {
                    Name = txtMCustName.Text.Trim(),
                    Address = txtMAddress.Text.Trim(),
                    ContactNumber = txtMContact.Text.Trim()
                };
                DataBaseHelper.AddCustomer(cust);

                var sched = new MillingSchedule
                {
                    Customer = cust,
                    ScheduleDate = dtpMDate.Value,
                    DeliveryDate = dtpDeliveryDate.Value,
                    MillingType = cmbMType.SelectedItem.ToString(),
                    QuantityKg = qty,
                    Status = "Pending"
                };
                DataBaseHelper.AddMillingSchedule(sched);

                DataBaseHelper.LogActivity(
                    AppData.CurrentUserId,
                    $"Added milling schedule for {cust.Name} ({sched.MillingType}, {qty} kg)",
                    "Add Schedule");

                LoadAllDataFromDb();
                RefreshMillingGrid();
                RefreshDashboard();
                pnlAddMilling.Visible = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to save milling schedule: " + ex.Message,
                    "DB Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancelMilling_Click(object sender, EventArgs e)
        {
            pnlAddMilling.Visible = false;
        }

        private void dgvMillingSchedule_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == dgvMillingSchedule.Columns["Edit"].Index && e.RowIndex >= 0)
            {
                var sched = AppData.Schedules[e.RowIndex];
                string next = sched.Status == "Pending" ? "On-going"
                            : sched.Status == "On-going" ? "Completed"
                            : "Pending";

                if (MessageBox.Show($"Change status of {sched.Customer.Name}'s schedule to '{next}'?",
                    "Update Status", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    try
                    {
                        sched.Status = next;
                        DataBaseHelper.UpdateMillingSchedule(sched);

                        DataBaseHelper.LogActivity(
                            AppData.CurrentUserId,
                            $"Updated milling schedule status of {sched.Customer.Name} to {next}",
                            "Update Schedule");

                        LoadAllDataFromDb();
                        RefreshMillingGrid();
                        RefreshDashboard();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Failed to update schedule: " + ex.Message,
                            "DB Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void btnAddProduct_Click(object sender, EventArgs e)
        {
            txtProductName.Clear();
            cmbRiceType.SelectedIndex = -1;
            txtStock.Clear();
            txtPrice.Clear();
            txtThreshold.Clear();
            pnlAddProduct.Visible = true;
            pnlAddProduct.BringToFront();
        }

        private void btnSaveProduct_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtProductName.Text))
            { MessageBox.Show("Product name is required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning); txtProductName.Focus(); return; }

            if (AppData.Products.Any(p => p.Name.ToLower() == txtProductName.Text.Trim().ToLower()))
            { MessageBox.Show("Product name already exists.", "Duplicate", MessageBoxButtons.OK, MessageBoxIcon.Warning); txtProductName.Focus(); return; }

            if (cmbRiceType.SelectedIndex == -1)
            { MessageBox.Show("Please select a rice type.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning); cmbRiceType.Focus(); return; }

            if (!double.TryParse(txtStock.Text, out double stock) || stock < 0)
            { MessageBox.Show("Enter a valid stock quantity.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning); txtStock.Focus(); return; }

            if (!double.TryParse(txtPrice.Text, out double price) || price <= 0)
            { MessageBox.Show("Enter a valid price.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning); txtPrice.Focus(); return; }

            double threshold = 50;
            if (!string.IsNullOrWhiteSpace(txtThreshold.Text))
            {
                if (!double.TryParse(txtThreshold.Text, out threshold) || threshold < 0)
                {
                    MessageBox.Show("Low stock threshold must be a valid number.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtThreshold.Focus(); return;
                }
            }

            try
            {
                var product = new Product
                {
                    Name = txtProductName.Text.Trim(),
                    RiceType = cmbRiceType.SelectedItem.ToString(),
                    Stock = stock,
                    Price = price,
                    Threshold = threshold
                };

                DataBaseHelper.AddProduct(product);

                DataBaseHelper.LogActivity(
                    AppData.CurrentUserId,
                    $"Added product {product.Name} ({product.RiceType}, {stock} kg)",
                    "Add Product");

                LoadAllDataFromDb();
                RefreshInventoryGrid();
                RefreshDashboard();
                pnlAddProduct.Visible = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to save product: " + ex.Message,
                    "DB Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancelProduct_Click(object sender, EventArgs e)
        {
            pnlAddProduct.Visible = false;
        }

        private void btnRestock_Click(object sender, EventArgs e)
        {
            if (AppData.Products.Count == 0)
            { MessageBox.Show("No products to restock.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information); return; }

            txtRestockQty.Clear();
            cmbRestockProduct.SelectedIndex = -1;
            pnlRestock.Visible = true;
            pnlRestock.BringToFront();
        }

        private void btnSaveRestock_Click(object sender, EventArgs e)
        {
            if (cmbRestockProduct.SelectedIndex == -1)
            { MessageBox.Show("Please select a product.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }

            if (!double.TryParse(txtRestockQty.Text, out double qty) || qty <= 0)
            { MessageBox.Show("Enter a valid quantity.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning); txtRestockQty.Focus(); return; }

            try
            {
                var product = AppData.Products[cmbRestockProduct.SelectedIndex];
                product.Stock += qty;

                DataBaseHelper.UpdateProduct(product);

                DataBaseHelper.LogActivity(
                    AppData.CurrentUserId,
                    $"Restocked {product.Name} (+{qty} kg)",
                    "Restock");

                LoadAllDataFromDb();
                RefreshInventoryGrid();
                RefreshDashboard();
                pnlRestock.Visible = false;
                MessageBox.Show("Restocked successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to restock: " + ex.Message,
                    "DB Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancelRestock_Click(object sender, EventArgs e)
        {
            pnlRestock.Visible = false;
        }

        private void dgvInventory_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == dgvInventory.Columns["Delete"].Index && e.RowIndex >= 0)
            {
                if (MessageBox.Show("Delete this product?", "Confirm",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                {
                    try
                    {
                        var product = AppData.Products[e.RowIndex];

                        DataBaseHelper.DeleteProduct(product.Id);

                        DataBaseHelper.LogActivity(
                            AppData.CurrentUserId,
                            $"Deleted product {product.Name}",
                            "Delete Product");

                        LoadAllDataFromDb();
                        RefreshInventoryGrid();
                        RefreshDashboard();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Failed to delete product: " + ex.Message,
                            "DB Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            pnlLogoutConfirm.Visible = true;
            pnlLogoutConfirm.BringToFront();
        }

        private void btnLogoutYes_Click(object sender, EventArgs e)
        {
            new LoginForm().Show();
            this.Close();
        }

        private void btnLogoutNo_Click(object sender, EventArgs e)
        {
            pnlLogoutConfirm.Visible = false;
        }

        private void pnlTitleBar_MouseDown(object sender, MouseEventArgs e)
        {
            dragOffset = new Point(e.X, e.Y);
        }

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
            lblDateTime.Text = DateTime.Now.ToString("ddd, MMM dd yyyy  |  hh:mm tt");
        }
    }
}