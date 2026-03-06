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
    public partial class LoginForm : Form
    {
        private bool isPasswordVisible = false;

        public LoginForm()
        {
            InitializeComponent();
            lnkForgotPassword.Enabled = true;
            lblError.Visible = false;
            OpenEyeButtonLogin.Visible = true;
            CloseEyeButtonLogin.Visible = false;
            txtPassword.PasswordChar = '●';
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            lblError.Visible = false;

            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();

            if (string.IsNullOrEmpty(username) && string.IsNullOrEmpty(password))
            {
                ShowError("Please fill in all fields.");
                txtUsername.Focus();
                return;
            }

            if (string.IsNullOrEmpty(username))
            {
                ShowError("Username is required.");
                txtUsername.Focus();
                return;
            }

            if (username.Length < 3)
            {
                ShowError("Username must be at least 3 characters.");
                txtUsername.Focus();
                return;
            }

            if (string.IsNullOrEmpty(password))
            {
                ShowError("Password is required.");
                txtPassword.Focus();
                return;
            }

            if (password.Length < 6)
            {
                ShowError("Password must be at least 6 characters.");
                txtPassword.Focus();
                return;
            }

            if (username == "admin" && password == "admin123")
            {
                MainForm main = new MainForm();
                main.Show();
                this.Hide();
            }
            else
            {
                ShowError("Invalid username or password.");
                txtPassword.Clear();
                txtPassword.Focus();
            }
        }

        private void ShowError(string message)
        {
            lblError.Text = "⚠ " + message;
            lblError.Visible = true;
            ShakeForm();
        }

        private void ShakeForm()
        {
            Point original = this.Location;
            int shakeAmount = 5;

            for (int i = 0; i < 6; i++)
            {
                this.Location = new Point(
                    original.X + (i % 2 == 0 ? shakeAmount : -shakeAmount),
                    original.Y
                );
                System.Threading.Thread.Sleep(30);
                Application.DoEvents();
            }
    
            this.Location = original;
        }

        private void txtUsername_TextChanged(object sender, EventArgs e)
        {
            lblError.Visible = false;
        }

        private void txtPassword_TextChanged(object sender, EventArgs e)
        {
            lblError.Visible = false;
        }

        private void txtUsername_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
                txtPassword.Focus();
        }

        private void txtPassword_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
                btnLogin_Click(sender, e);
        }

        private void lnkForgotPassword_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            MessageBox.Show("This feature is not done yet.",
                "Forgot Password", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void OpenEyeButtonLogin_Click(object sender, EventArgs e)
        {
            isPasswordVisible = true;
            txtPassword.PasswordChar = '\0';
            OpenEyeButtonLogin.Visible = false;
            CloseEyeButtonLogin.Visible = true;
        }

        private void CloseEyeButtonLogin_Click(object sender, EventArgs e)
        {
            isPasswordVisible = false;
            txtPassword.PasswordChar = '●';
            CloseEyeButtonLogin.Visible = false;
            OpenEyeButtonLogin.Visible = true;
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {
        }
    }
}