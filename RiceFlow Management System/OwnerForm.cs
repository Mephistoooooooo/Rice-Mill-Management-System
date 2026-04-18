using System;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;

namespace RiceMillManagement
{
	public partial class OwnerForm : Form
	{
		private DataTable _expensesTable;
		private DataTable _profitTable;
		private DataTable _salesTable;
		private DataTable _customerTable;

		private readonly Color _sidebarNormal = Color.FromArgb(32, 44, 62);
		private readonly Color _sidebarActive = Color.FromArgb(255, 193, 7);
		private readonly Color _sidebarDanger = Color.FromArgb(214, 48, 49);
		private readonly Color _pageBack = Color.FromArgb(26, 35, 50);
		private readonly Color _cardBackground = Color.FromArgb(45, 60, 80);
		private readonly Color _textDark = Color.FromArgb(34, 40, 49);
		private readonly Color _textLight = Color.FromArgb(200, 200, 200);
		private readonly Color _textMuted = Color.FromArgb(160, 160, 160);

		public OwnerForm()
		{
			InitializeComponent();

			WireEvents();
			InitializeExpenseTable();
			InitializeReportTables();
			InitializeComboBoxes();
			ApplyModernUi();
		}

		private void WireEvents()
		{
			Load += OwnerForm_Load;
			timerClock.Tick += timerClock_Tick;

			btnDashboard.Click += btnDashboard_Click;
			btnReports.Click += btnReports_Click;
			btnExpenses.Click += btnExpenses_Click;
			btnLogout.Click += btnLogout_Click;

			btnAddExpense.Click += BtnAddExpense_Click;
			btnClearExpense.Click += BtnClearExpense_Click;

			txtAmount.KeyPress += TxtAmount_KeyPress;
		}

		private void OwnerForm_Load(object sender, EventArgs e)
		{
			UpdateDateTimeLabels();
			timerClock.Start();

			dgvExpenses.DataSource = _expensesTable;
			dgvProfitReport.DataSource = _profitTable;
			dgvSalesSummary.DataSource = _salesTable;
			dgvCustomerSummary.DataSource = _customerTable;

			RefreshDashboard();
			RefreshReports();
			OpenDashboard();
		}

		private void timerClock_Tick(object sender, EventArgs e)
		{
			UpdateDateTimeLabels();
		}

		private void UpdateDateTimeLabels()
		{
			string nowText = DateTime.Now.ToString("dddd, MMMM dd, yyyy  hh:mm:ss tt");
			lblDateTime.Text = nowText;
			toolStripStatusTime.Text = nowText;
		}

		private void InitializeExpenseTable()
		{
			_expensesTable = new DataTable();
			_expensesTable.Columns.Add("Date", typeof(string));
			_expensesTable.Columns.Add("Milling Cycle", typeof(string));
			_expensesTable.Columns.Add("Expense Type", typeof(string));
			_expensesTable.Columns.Add("Amount", typeof(decimal));
			_expensesTable.Columns.Add("Notes", typeof(string));
		}

		private void InitializeReportTables()
		{
			_profitTable = new DataTable();
			_profitTable.Columns.Add("Metric", typeof(string));
			_profitTable.Columns.Add("Value", typeof(string));

			_salesTable = new DataTable();
			_salesTable.Columns.Add("Summary", typeof(string));
			_salesTable.Columns.Add("Details", typeof(string));

			_customerTable = new DataTable();
			_customerTable.Columns.Add("Customer Info", typeof(string));
			_customerTable.Columns.Add("Details", typeof(string));
		}

		private void InitializeComboBoxes()
		{
			cmbCycle.Items.Clear();
			cmbCycle.Items.AddRange(new object[]
			{
				"Cycle 1",
				"Cycle 2",
				"Cycle 3",
				"Cycle 4"
			});

			cmbExpenseType.Items.Clear();
			cmbExpenseType.Items.AddRange(new object[]
			{
				"Hand-fee",
				"Cargo",
				"Labor"
			});

			if (cmbCycle.Items.Count > 0)
				cmbCycle.SelectedIndex = 0;

			if (cmbExpenseType.Items.Count > 0)
				cmbExpenseType.SelectedIndex = 0;
		}

		private void ApplyModernUi()
		{
			BackColor = _pageBack;
			MinimumSize = new Size(1200, 740);
			FormBorderStyle = FormBorderStyle.Sizable;
			MaximizeBox = true;

			EnableDoubleBuffer(panelMain);
			EnableDoubleBuffer(panelDashboard);
			EnableDoubleBuffer(panelReports);
			EnableDoubleBuffer(panelExpenses);

			toolStripStatusLabel.Spring = true;
			toolStripStatusTime.Alignment = ToolStripItemAlignment.Right;

			StyleNavButton(btnDashboard);
			StyleNavButton(btnReports);
			StyleNavButton(btnExpenses);
			StyleDangerButton(btnLogout);

			StylePrimaryButton(btnAddExpense);
			StyleSecondaryButton(btnClearExpense);

			StyleInput(txtAmount);
			StyleInput(txtNotes);
			StyleCombo(cmbCycle);
			StyleCombo(cmbExpenseType);
			StyleDatePicker(dtpExpenseDate);

			StyleCard(panelCardSales, Color.FromArgb(52, 152, 219));
			StyleCard(panelCardExpenses, Color.FromArgb(231, 76, 60));
			StyleCard(panelCardProfit, Color.FromArgb(39, 174, 96));
			StyleCard(panelCardCycles, Color.FromArgb(155, 89, 182));

			StyleGrid(dgvExpenses);
			StyleGrid(dgvProfitReport);
			StyleGrid(dgvSalesSummary);
			StyleGrid(dgvCustomerSummary);


			grpDashboardNotes.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;

			grpProfitReport.Anchor = AnchorStyles.Top | AnchorStyles.Left;
			grpSalesSummary.Anchor = AnchorStyles.Top | AnchorStyles.Right;
			grpCustomerSummary.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;

			grpExpenseEntry.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
			grpExpenseList.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
		}

		private void EnableDoubleBuffer(Control control)
		{
			typeof(Control)
				.GetProperty("DoubleBuffered", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
				?.SetValue(control, true, null);
		}

		private void StyleNavButton(Button button)
		{
			button.FlatAppearance.BorderSize = 0;
			button.FlatAppearance.MouseOverBackColor = Color.FromArgb(50, 65, 85);
			button.FlatAppearance.MouseDownBackColor = _sidebarActive;
			button.ForeColor = Color.White;
			button.TextAlign = ContentAlignment.MiddleLeft;
			button.Padding = new Padding(18, 0, 0, 0);
			button.Height = 48;
			button.BackColor = _sidebarNormal;
		}

		private void StyleDangerButton(Button button)
		{
			button.FlatAppearance.BorderSize = 0;
			button.FlatAppearance.MouseOverBackColor = Color.FromArgb(190, 35, 40);
			button.FlatAppearance.MouseDownBackColor = Color.FromArgb(170, 30, 35);
			button.ForeColor = Color.White;
			button.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
			button.BackColor = _sidebarDanger;
		}

		private void StylePrimaryButton(Button button)
		{
			button.FlatAppearance.BorderSize = 0;
			button.FlatAppearance.MouseOverBackColor = Color.FromArgb(255, 208, 70);
			button.FlatAppearance.MouseDownBackColor = Color.FromArgb(255, 193, 7);
			button.BackColor = _sidebarActive;
			button.ForeColor = Color.White;
			button.Cursor = Cursors.Hand;
		}

		private void StyleSecondaryButton(Button button)
		{
			button.FlatAppearance.BorderSize = 0;
			button.FlatAppearance.MouseOverBackColor = Color.FromArgb(100, 110, 130);
			button.FlatAppearance.MouseDownBackColor = Color.FromArgb(85, 95, 115);
			button.BackColor = Color.FromArgb(90, 100, 120);
			button.ForeColor = Color.White;
			button.Cursor = Cursors.Hand;
			button.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
		}

		private void StyleInput(TextBox textBox)
		{
			textBox.BorderStyle = BorderStyle.FixedSingle;
			textBox.BackColor = Color.FromArgb(60, 75, 95);
			textBox.ForeColor = Color.White;
			textBox.Font = new Font("Segoe UI", 10F);
		}

		private void StyleCombo(ComboBox comboBox)
		{
			comboBox.FlatStyle = FlatStyle.Flat;
			comboBox.BackColor = Color.FromArgb(60, 75, 95);
			comboBox.ForeColor = Color.White;
			comboBox.Font = new Font("Segoe UI", 10F);
		}

		private void StyleDatePicker(DateTimePicker picker)
		{
			picker.CalendarMonthBackground = Color.FromArgb(60, 75, 95);
			picker.CalendarForeColor = Color.White;
			picker.BackColor = Color.FromArgb(60, 75, 95);
			picker.ForeColor = Color.White;
			picker.Font = new Font("Segoe UI", 10F);
		}

		private void StyleCard(Panel panel, Color accentColor)
		{
			panel.BackColor = _cardBackground;
			panel.BorderStyle = BorderStyle.FixedSingle;
			panel.ForeColor = Color.White;

			if (!panel.Controls.OfType<Panel>().Any(p => p.Tag?.ToString() == "accent"))
			{
				Panel accent = new Panel
				{
					Tag = "accent",
					Dock = DockStyle.Top,
					Height = 3,
					BackColor = accentColor
				};
				panel.Controls.Add(accent);
				accent.BringToFront();
			}

			foreach (Label lbl in panel.Controls.OfType<Label>())
			{
				if (lbl.Font.Bold && lbl.Font.Size >= 18)
					lbl.ForeColor = Color.White;
				else if (lbl.Font.Bold)
					lbl.ForeColor = _textMuted;
				else
					lbl.ForeColor = _textMuted;
			}
		}

		private void StyleGrid(DataGridView dgv)
		{
			dgv.EnableHeadersVisualStyles = false;
			dgv.BorderStyle = BorderStyle.None;
			dgv.BackgroundColor = _cardBackground;
			dgv.GridColor = Color.FromArgb(70, 85, 110);

			dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(35, 50, 70);
			dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
			dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
			dgv.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
			dgv.ColumnHeadersHeight = 38;

			dgv.DefaultCellStyle.BackColor = _cardBackground;
			dgv.DefaultCellStyle.ForeColor = Color.White;
			dgv.DefaultCellStyle.SelectionBackColor = Color.FromArgb(255, 193, 7);
			dgv.DefaultCellStyle.SelectionForeColor = Color.Black;
			dgv.DefaultCellStyle.Font = new Font("Segoe UI", 9.5F);
			dgv.DefaultCellStyle.Padding = new Padding(4);

			dgv.RowTemplate.Height = 34;
			dgv.RowHeadersVisible = false;
			dgv.AllowUserToAddRows = false;
			dgv.AllowUserToDeleteRows = false;
			dgv.ReadOnly = true;
			dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
			dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
			dgv.MultiSelect = false;
		}

		private void btnDashboard_Click(object sender, EventArgs e)
		{
			OpenDashboard();
		}

		private void btnReports_Click(object sender, EventArgs e)
		{
			OpenReports();
		}

		private void btnExpenses_Click(object sender, EventArgs e)
		{
			OpenExpenses();
		}

		private void btnLogout_Click(object sender, EventArgs e)
		{
			DialogResult result = MessageBox.Show(
				"Are you sure you want to logout?",
				"Logout Confirmation",
				MessageBoxButtons.YesNo,
				MessageBoxIcon.Question);

			if (result == DialogResult.Yes)
			{
				Close();
			}
		}

		private void OpenDashboard()
		{
			lblHeaderTitle.Text = "Owner Dashboard";
			lblHeaderSubtitle.Text = "Overview of business performance and quick insights";

			panelDashboard.Visible = true;
			panelReports.Visible = false;
			panelExpenses.Visible = false;

			SetActiveButton(btnDashboard);
			toolStripStatusLabel.Text = "Viewing Dashboard";

			RefreshDashboard();
		}

		private void OpenReports()
		{
			lblHeaderTitle.Text = "Reports";
			lblHeaderSubtitle.Text = "Summaries for profit, expenses, and current placeholders";

			panelDashboard.Visible = false;
			panelReports.Visible = true;
			panelExpenses.Visible = false;

			SetActiveButton(btnReports);
			toolStripStatusLabel.Text = "Viewing Reports";

			RefreshReports();
		}

		private void OpenExpenses()
		{
			lblHeaderTitle.Text = "Expenses";
			lblHeaderSubtitle.Text = "Record hand-fees, cargo, and labor costs per milling cycle";

			panelDashboard.Visible = false;
			panelReports.Visible = false;
			panelExpenses.Visible = true;

			SetActiveButton(btnExpenses);
			toolStripStatusLabel.Text = "Viewing Expenses";
		}

		private void SetActiveButton(Button activeButton)
		{
			btnDashboard.BackColor = _sidebarNormal;
			btnReports.BackColor = _sidebarNormal;
			btnExpenses.BackColor = _sidebarNormal;

			activeButton.BackColor = _sidebarActive;
		}

		private void BtnAddExpense_Click(object sender, EventArgs e)
		{
			if (!ValidateExpenseInput(out decimal amount))
				return;

			_expensesTable.Rows.Add(
				dtpExpenseDate.Value.ToString("yyyy-MM-dd"),
				cmbCycle.Text,
				cmbExpenseType.Text,
				amount,
				txtNotes.Text.Trim()
			);

			ClearExpenseInputs();
			RefreshDashboard();
			RefreshReports();

			toolStripStatusLabel.Text = "Expense added successfully";
			MessageBox.Show("Expense added successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
		}

		private bool ValidateExpenseInput(out decimal amount)
		{
			amount = 0m;

			if (cmbCycle.SelectedIndex < 0)
			{
				MessageBox.Show("Please select a milling cycle.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				cmbCycle.Focus();
				return false;
			}

			if (cmbExpenseType.SelectedIndex < 0)
			{
				MessageBox.Show("Please select an expense type.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				cmbExpenseType.Focus();
				return false;
			}

			if (string.IsNullOrWhiteSpace(txtAmount.Text))
			{
				MessageBox.Show("Please enter an amount.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				txtAmount.Focus();
				return false;
			}

			if (!decimal.TryParse(txtAmount.Text, NumberStyles.Number, CultureInfo.CurrentCulture, out amount))
			{
				MessageBox.Show("Amount must be a valid number.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				txtAmount.Focus();
				txtAmount.SelectAll();
				return false;
			}

			if (amount <= 0)
			{
				MessageBox.Show("Amount must be greater than zero.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				txtAmount.Focus();
				txtAmount.SelectAll();
				return false;
			}

			return true;
		}

		private void BtnClearExpense_Click(object sender, EventArgs e)
		{
			ClearExpenseInputs();
			toolStripStatusLabel.Text = "Expense entry cleared";
		}

		private void ClearExpenseInputs()
		{
			if (cmbCycle.Items.Count > 0)
				cmbCycle.SelectedIndex = 0;

			if (cmbExpenseType.Items.Count > 0)
				cmbExpenseType.SelectedIndex = 0;

			dtpExpenseDate.Value = DateTime.Today;
			txtAmount.Clear();
			txtNotes.Clear();
			txtAmount.Focus();
		}

		private void TxtAmount_KeyPress(object sender, KeyPressEventArgs e)
		{
			char decimalSeparator = Convert.ToChar(CultureInfo.CurrentCulture.NumberFormat.NumberDecimalSeparator);

			bool isDigit = char.IsDigit(e.KeyChar);
			bool isControl = char.IsControl(e.KeyChar);
			bool isDecimal = e.KeyChar == decimalSeparator;

			if (!isDigit && !isControl && !isDecimal)
			{
				e.Handled = true;
				return;
			}

			if (isDecimal && txtAmount.Text.Contains(decimalSeparator))
			{
				e.Handled = true;
			}
		}

		private decimal GetTotalExpenses()
		{
			if (_expensesTable == null || _expensesTable.Rows.Count == 0)
				return 0m;

			return _expensesTable.AsEnumerable()
								 .Where(r => r["Amount"] != DBNull.Value)
								 .Sum(r => Convert.ToDecimal(r["Amount"]));
		}

		private int GetDistinctCycleCount()
		{
			if (_expensesTable == null || _expensesTable.Rows.Count == 0)
				return 0;

			return _expensesTable.AsEnumerable()
								 .Select(r => r["Milling Cycle"].ToString())
								 .Where(v => !string.IsNullOrWhiteSpace(v))
								 .Distinct()
								 .Count();
		}

		private void RefreshDashboard()
		{
			decimal totalExpenses = GetTotalExpenses();
			decimal totalSales = 0m;
			decimal netProfit = totalSales - totalExpenses;
			int cycleCount = GetDistinctCycleCount();
			int expenseCount = _expensesTable.Rows.Count;

			lblTotalSalesValue.Text = $"₱{totalSales:N2}";
			lblTotalExpensesValue.Text = $"₱{totalExpenses:N2}";
			lblNetProfitValue.Text = $"₱{netProfit:N2}";
			lblTrackedCyclesValue.Text = cycleCount.ToString();

			lblDashboardInfo.Text =
				"Business Overview\r\n\r\n" +
				$"• Total expense entries: {expenseCount}\r\n" +
				$"• Tracked milling cycles: {cycleCount}\r\n" +
				$"• Current total expenses: ₱{totalExpenses:N2}\r\n" +
				$"• Estimated net profit: ₱{netProfit:N2}\r\n\r\n";

		}

		private void RefreshReports()
		{
			decimal totalExpenses = GetTotalExpenses();
			decimal totalSales = 0m;
			decimal netProfit = totalSales - totalExpenses;

			_profitTable.Rows.Clear();
			_profitTable.Rows.Add("Total Sales", $"₱{totalSales:N2}");
			_profitTable.Rows.Add("Total Expenses", $"₱{totalExpenses:N2}");
			_profitTable.Rows.Add("Net Profit", $"₱{netProfit:N2}");
			_profitTable.Rows.Add("Tracked Cycles", GetDistinctCycleCount().ToString());
			_profitTable.Rows.Add("Expense Entries", _expensesTable.Rows.Count.ToString());

			_salesTable.Rows.Clear();
			_salesTable.Rows.Add(" ");
			_salesTable.Rows.Add(" ");
			_salesTable.Rows.Add(" ");

			_customerTable.Rows.Clear();
			_customerTable.Rows.Add(" ");
			_customerTable.Rows.Add(" ");
			_customerTable.Rows.Add(" ");

			FormatExpenseColumns();
		}

		private void FormatExpenseColumns()
		{
			if (dgvExpenses.Columns.Count == 0)
				return;

			if (dgvExpenses.Columns.Contains("Amount"))
			{
				dgvExpenses.Columns["Amount"].DefaultCellStyle.Format = "N2";
				dgvExpenses.Columns["Amount"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
			}

			if (dgvExpenses.Columns.Contains("Date"))
			{
				dgvExpenses.Columns["Date"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
			}
		}
	}
}