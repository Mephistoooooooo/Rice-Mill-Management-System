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
        public MainForm()
        {
            InitializeComponent();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            SetActivePage(btnDashboard, pnlDashboard, "Dashboard", "Overview of today's operations");
            clockTimer.Start();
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
        }

        private void btnOrders_Click(object sender, EventArgs e)
        {
            SetActivePage(btnOrders, pnlOrders, "Sales & Orders", "Create and manage customer orders");
            MessageBox.Show("This feature is not done yet.", "Coming Soon", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnInventory_Click(object sender, EventArgs e)
        {
            SetActivePage(btnInventory, pnlInventory, "Inventory", "Track and manage rice stock levels");
            MessageBox.Show("This feature is not done yet.", "Coming Soon", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnCustomers_Click(object sender, EventArgs e)
        {
            SetActivePage(btnCustomers, pnlCustomers, "Customers", "Manage customer records");
            MessageBox.Show("This feature is not done yet.", "Coming Soon", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnReports_Click(object sender, EventArgs e)
        {
            SetActivePage(btnReports, pnlReports, "Reports", "View sales and inventory reports");
            MessageBox.Show("This feature is not done yet.", "Coming Soon", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void clockTimer_Tick(object sender, EventArgs e)
        {
            lblDateTime.Text = DateTime.Now.ToString("ddd, MMM dd yyyy  |  hh:mm:ss tt");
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
    }
}