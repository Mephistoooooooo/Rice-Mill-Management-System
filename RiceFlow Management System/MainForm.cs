using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace RiceFlow_Management_System
{
    public partial class MainForm : Form
    {
        private Point dragOffset;
        private List<Product> products = new List<Product>();
        private int nextProductId = 1;

        public MainForm()
        {
            InitializeComponent();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            SetActivePage(btnDashboard, pnlDashboard, "Dashboard", "Overview of today's operations");
            clockTimer.Start();
            btnClose.Location = new Point(pnlTitleBar.Width - 32, 0);
            btnMaximize.Location = new Point(pnlTitleBar.Width - 64, 0);
            btnMinimize.Location = new Point(pnlTitleBar.Width - 96, 0);
            SetupInventoryColumns();
            LoadDashboardData();
        }

        private void MainForm_Resize(object sender, EventArgs e)
        {
            btnClose.Location = new Point(pnlTitleBar.Width - 32, 0);
            btnMaximize.Location = new Point(pnlTitleBar.Width - 64, 0);
            btnMinimize.Location = new Point(pnlTitleBar.Width - 96, 0);
        }

        private void SetupInventoryColumns()
        {
            dgvInventory.Columns.Clear();
            dgvInventory.Columns.Add("ProductName", "Product Name");
            dgvInventory.Columns.Add("RiceType", "Rice Type");
            dgvInventory.Columns.Add("Stock", "Stock (kg)");
            dgvInventory.Columns.Add("Price", "Price/kg (₱)");
            dgvInventory.Columns.Add("Threshold", "Low Stock (kg)");

            DataGridViewButtonColumn deleteBtn = new DataGridViewButtonColumn();
            deleteBtn.Name = "Delete";
            deleteBtn.HeaderText = "Action";
            deleteBtn.Text = "Delete";
            deleteBtn.UseColumnTextForButtonValue = true;
            deleteBtn.Width = 80;
            deleteBtn.FlatStyle = FlatStyle.Flat;
            dgvInventory.Columns.Add(deleteBtn);

            dgvInventory.Columns["ProductName"].Width = 180;
            dgvInventory.Columns["RiceType"].Width = 100;
            dgvInventory.Columns["Stock"].Width = 90;
            dgvInventory.Columns["Price"].Width = 90;
            dgvInventory.Columns["Threshold"].Width = 110;

            dgvInventory.CellClick += dgvInventory_CellClick;
        }

        private void RefreshInventoryGrid()
        {
            dgvInventory.Rows.Clear();
            foreach (Product p in products)
            {
                dgvInventory.Rows.Add(
                    p.Name,
                    p.RiceType,
                    p.Stock + " kg",
                    "₱" + p.Price,
                    p.Threshold + " kg"
                );
            }
            lblInventoryCount.Text = "Total Products: " + products.Count;
        }

        private void RefreshDashboard()
        {
            double totalStock = 0;
            foreach (Product p in products)
                totalStock += p.Stock;

            lblStockValue.Text = totalStock > 0 ? totalStock + " kg" : "0 kg";
            lblCustsValue.Text = "5";

            dgvLowStock.Rows.Clear();
            bool hasLowStock = false;
            foreach (Product p in products)
            {
                if (p.Stock <= p.Threshold)
                {
                    dgvLowStock.Rows.Add(p.Name, p.Stock + " kg", "Low");
                    hasLowStock = true;
                }
            }

            if (!hasLowStock && products.Count > 0)
            {
                dgvLowStock.Rows.Clear();
            }
        }

        private void LoadDashboardData()
        {
            lblSalesValue.Text = "₱2,620";
            lblOrdersValue.Text = "3";
            lblStockValue.Text = "0 kg";
            lblCustsValue.Text = "5";

            dgvLowStock.Columns.Clear();
            dgvLowStock.RowHeadersVisible = false;
            dgvLowStock.AllowUserToAddRows = false;
            dgvLowStock.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvLowStock.DefaultCellStyle.SelectionBackColor = Color.FromArgb(38, 42, 60);
            dgvLowStock.DefaultCellStyle.SelectionForeColor = Color.FromArgb(232, 234, 240);
            dgvLowStock.Columns.Add("Product", "Product");
            dgvLowStock.Columns.Add("Stock", "Stock");
            dgvLowStock.Columns.Add("Status", "Status");
            dgvLowStock.Columns["Product"].Width = 140;
            dgvLowStock.Columns["Stock"].Width = 70;
            dgvLowStock.Columns["Status"].Width = 70;

            dataGridView1.Columns.Clear();
            dataGridView1.RowHeadersVisible = false;
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.DefaultCellStyle.SelectionBackColor = Color.FromArgb(38, 42, 60);
            dataGridView1.DefaultCellStyle.SelectionForeColor = Color.FromArgb(232, 234, 240);
            dataGridView1.Columns.Add("Order", "Order #");
            dataGridView1.Columns.Add("Customer", "Customer");
            dataGridView1.Columns.Add("Amount", "Amount");
            dataGridView1.Columns.Add("Status", "Status");
            dataGridView1.Columns["Order"].Width = 70;
            dataGridView1.Columns["Customer"].Width = 150;
            dataGridView1.Columns["Amount"].Width = 80;
            dataGridView1.Columns["Status"].Width = 80;
            dataGridView1.Rows.Add("#0001", "Dustine Santos", "₱840", "Done");
            dataGridView1.Rows.Add("#0002", "Jester Poblete", "₱1,210", "Done");
            dataGridView1.Rows.Add("#0003", "Philip Deyto", "₱570", "Pending");
        }

        private void pnlTitleBar_MouseDown(object sender, MouseEventArgs e)
        {
            dragOffset = new Point(e.X, e.Y);
        }

        private void pnlTitleBar_MouseMove(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                this.Location = new Point(
                    this.Location.X + e.X - dragOffset.X,
                    this.Location.Y + e.Y - dragOffset.Y
                );
            }
        }

        private void SetActivePage(Button activeBtn, Panel activePanel, string title, string subtitle)
        {
            pnlDashboard.Visible = false;
            pnlOrders.Visible = false;
            pnlInventory.Visible = false;
            pnlCustomers.Visible = false;
            pnlReports.Visible = false;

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

        private void btnDashboard_Click(object sender, EventArgs e)
        {
            SetActivePage(btnDashboard, pnlDashboard, "Dashboard", "Overview of today's operations");
            RefreshDashboard();
        }

        private void btnOrders_Click(object sender, EventArgs e)
        {
            SetActivePage(btnOrders, pnlOrders, "Sales & Orders", "Create and manage customer orders");
        }

        private void btnInventory_Click(object sender, EventArgs e)
        {
            SetActivePage(btnInventory, pnlInventory, "Inventory", "Track and manage rice stock levels");
            pnlAddProduct.Visible = false;
        }

        private void btnCustomers_Click(object sender, EventArgs e)
        {
            SetActivePage(btnCustomers, pnlCustomers, "Customers", "Manage customer records");
        }

        private void btnReports_Click(object sender, EventArgs e)
        {
            SetActivePage(btnReports, pnlReports, "Reports", "View sales and inventory reports");
        }

        private void clockTimer_Tick(object sender, EventArgs e)
        {
            lblDateTime.Text = DateTime.Now.ToString("ddd, MMM dd yyyy  |  hh:mm:ss tt");
        }

        private void btnAddProduct_Click(object sender, EventArgs e)
        {
            txtProductName.Clear();
            comboBox1.SelectedIndex = -1;
            txtStock.Clear();
            txtPrice.Clear();
            txtThreshold.Clear();
            pnlAddProduct.Visible = true;
            pnlAddProduct.BringToFront();
        }

        private void btnSaveProduct_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtProductName.Text))
            {
                MessageBox.Show("Product name is required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtProductName.Focus();
                return;
            }

            if (comboBox1.SelectedIndex == -1)
            {
                MessageBox.Show("Please select a rice type.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                comboBox1.Focus();
                return;
            }

            if (!double.TryParse(txtStock.Text, out double stock) || stock < 0)
            {
                MessageBox.Show("Enter a valid stock quantity.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtStock.Focus();
                return;
            }

            if (!double.TryParse(txtPrice.Text, out double price) || price <= 0)
            {
                MessageBox.Show("Enter a valid price.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPrice.Focus();
                return;
            }

            double threshold = 50;
            if (!string.IsNullOrWhiteSpace(txtThreshold.Text))
                double.TryParse(txtThreshold.Text, out threshold);

            Product newProduct = new Product
            {
                Id = nextProductId++,
                Name = txtProductName.Text.Trim(),
                RiceType = comboBox1.SelectedItem.ToString(),
                Stock = stock,
                Price = price,
                Threshold = threshold
            };

            products.Add(newProduct);
            RefreshInventoryGrid();
            RefreshDashboard();
            pnlAddProduct.Visible = false;
        }

        private void btnCancelProduct_Click(object sender, EventArgs e)
        {
            pnlAddProduct.Visible = false;
        }

        private void dgvInventory_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == dgvInventory.Columns["Delete"].Index && e.RowIndex >= 0)
            {
                DialogResult result = MessageBox.Show(
                    "Are you sure you want to delete this product?",
                    "Delete Product",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning
                );

                if (result == DialogResult.Yes)
                {
                    products.RemoveAt(e.RowIndex);
                    RefreshInventoryGrid();
                    RefreshDashboard();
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
            LoginForm login = new LoginForm();
            login.Show();
            this.Close();
        }

        private void btnLogoutNo_Click(object sender, EventArgs e)
        {
            pnlLogoutConfirm.Visible = false;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnMinimize_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }

        private void btnMaximize_Click(object sender, EventArgs e)
        {
            if (this.WindowState == FormWindowState.Maximized)
                this.WindowState = FormWindowState.Normal;
            else
                this.WindowState = FormWindowState.Maximized;
        }

        private void btnAddOrder_Click(object sender, EventArgs e)
        {

        }

        private void btnAddCustomer_Click(object sender, EventArgs e)
        {

        }
    }
}